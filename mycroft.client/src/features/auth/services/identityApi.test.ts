import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { IdentityApiError, identityApi } from './identityApi';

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
    });

    it('maps unauthorized login responses to the generic authorization message', async () => {
        fetchMock.mockResolvedValue(createResponse(401, { title: 'account details must not leak' }));

        await expect(identityApi.login({ email: 'person@example.com', password: 'wrong' }))
            .rejects.toMatchObject({
                name: 'IdentityApiError',
                statusCode: 401,
                message: 'Usuario no autorizado',
            });
    });

    it('uses the operation fallback for other HTTP errors', async () => {
        fetchMock.mockResolvedValue(createResponse(503, {}));

        await expect(identityApi.login({ email: 'person@example.com', password: 'password' }))
            .rejects.toMatchObject({
                statusCode: 503,
                message: 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.',
            });
    });

    it('maps network failures to an unavailable API error', async () => {
        fetchMock.mockRejectedValue(new TypeError('network unavailable'));

        await expect(identityApi.login({ email: 'person@example.com', password: 'password' }))
            .rejects.toEqual(expect.objectContaining<Partial<IdentityApiError>>({
                statusCode: 0,
                message: 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.',
            }));
    });

    it('aborts a login request that does not respond within the timeout', async () => {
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
        await rejection;

        expect(fetchMock.mock.calls[0]?.[1]?.signal?.aborted).toBe(true);
    });

    it('maps invalid JSON responses to an operation error', async () => {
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
    });
});