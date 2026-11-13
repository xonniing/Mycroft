import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { identityApi } from './identityApi';

const fetchMock = vi.fn<typeof fetch>();

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

describe('identityApi', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
        vi.useRealTimers();
    });

    it('sends credentials to the identity endpoint and returns the access token', async () => {
        fetchMock.mockResolvedValue(createResponse(200, { accessToken: 'session-token' }));

        await expect(identityApi.login({ email: 'person@example.com', password: 'password' }))
            .resolves.toEqual({ accessToken: 'session-token' });

        expect(fetchMock).toHaveBeenCalledWith('/api/v1/identity/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email: 'person@example.com', password: 'password' }),
            signal: expect.any(AbortSignal),
        });
        expect(fetchMock).toHaveBeenCalledTimes(1);
    });

    it.each([
        { status: 400, message: 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.' },
        { status: 401, message: 'Usuario no autorizado' },
    ])('does not retry HTTP $status responses', async ({ status, message }) => {
        fetchMock.mockResolvedValue(createResponse(status, { title: 'account details must not leak' }));

        await expect(identityApi.login({ email: 'person@example.com', password: 'wrong' }))
            .rejects.toMatchObject({
                name: 'IdentityApiError',
                statusCode: status,
                message,
            });

        expect(fetchMock).toHaveBeenCalledTimes(1);
    });

    it('retries 5xx responses with bounded backoff and fails after three attempts', async () => {
        vi.useFakeTimers();
        fetchMock.mockResolvedValue(createResponse(503, {}));

        const login = identityApi.login({ email: 'person@example.com', password: 'password' });
        const rejection = expect(login).rejects.toMatchObject({
            statusCode: 503,
            message: 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.',
        });

        await vi.advanceTimersByTimeAsync(1_000);
        expect(fetchMock).toHaveBeenCalledTimes(2);
        await vi.advanceTimersByTimeAsync(2_000);
        await rejection;

        expect(fetchMock).toHaveBeenCalledTimes(3);
    });

    it('retries a network failure and stops after a valid response', async () => {
        vi.useFakeTimers();
        fetchMock
            .mockRejectedValueOnce(new TypeError('network unavailable'))
            .mockResolvedValueOnce(createResponse(200, { accessToken: 'session-token' }));

        const login = identityApi.login({ email: 'person@example.com', password: 'password' });
        await vi.advanceTimersByTimeAsync(1_000);

        await expect(login).resolves.toEqual({ accessToken: 'session-token' });
        expect(fetchMock).toHaveBeenCalledTimes(2);
    });

    it('retries three requests that each exceed the timeout', async () => {
        vi.useFakeTimers();
        fetchMock.mockImplementation((_input, init) => new Promise((_resolve, reject) => {
            init?.signal?.addEventListener('abort', () => reject(new DOMException('Aborted', 'AbortError')));
        }));

        const login = identityApi.login({ email: 'person@example.com', password: 'password' });
        const rejection = expect(login).rejects.toMatchObject({
            statusCode: 0,
            message: 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.',
        });

        await vi.advanceTimersByTimeAsync(15_000);
        expect(fetchMock).toHaveBeenCalledTimes(1);
        await vi.advanceTimersByTimeAsync(1_000);
        expect(fetchMock).toHaveBeenCalledTimes(2);
        await vi.advanceTimersByTimeAsync(15_000);
        await vi.advanceTimersByTimeAsync(2_000);
        expect(fetchMock).toHaveBeenCalledTimes(3);
        await vi.advanceTimersByTimeAsync(15_000);
        await rejection;

        expect(fetchMock.mock.calls.map(([, init]) => init?.signal?.aborted)).toEqual([true, true, true]);
    });

    it('does not retry an invalid JSON response', async () => {
        fetchMock.mockResolvedValue({
            ok: true,
            status: 200,
            json: vi.fn().mockRejectedValue(new SyntaxError('invalid json')),
        } as unknown as Response);

        await expect(identityApi.login({ email: 'person@example.com', password: 'password' }))
            .rejects.toMatchObject({
                statusCode: 200,
                message: 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.',
            });

            expect(fetchMock).toHaveBeenCalledTimes(1);
    });
});