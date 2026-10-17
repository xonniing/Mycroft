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
    });

    it('sends login credentials to the identity endpoint and returns the challenge', async () => {
        fetchMock.mockResolvedValue(createResponse(200, { challengeId: 'challenge-1' }));

        await expect(identityApi.login({ email: 'person@example.com', password: 'password' }))
            .resolves.toEqual({ challengeId: 'challenge-1' });

        expect(fetchMock).toHaveBeenCalledWith('/api/v1/identity/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email: 'person@example.com', password: 'password' }),
        });
    });

    it('maps unauthorized responses to the generic authorization message', async () => {
        fetchMock.mockResolvedValue(createResponse(401, { title: 'account details must not leak' }));

        await expect(identityApi.verifyOtp({ challengeId: 'challenge-1', code: '001234' }))
            .rejects.toMatchObject({
                name: 'IdentityApiError',
                statusCode: 401,
                message: 'Usuario no autorizado',
            });
    });

    it('uses the operation fallback for other HTTP errors', async () => {
        fetchMock.mockResolvedValue(createResponse(503, {}));

        await expect(identityApi.resendOtp({ challengeId: 'challenge-1' }))
            .rejects.toMatchObject({
                statusCode: 503,
                message: 'No se pudo enviar un nuevo código. Inténtalo más tarde.',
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

    it('maps invalid JSON responses to an operation error', async () => {
        fetchMock.mockResolvedValue({
            ok: true,
            status: 200,
            json: vi.fn().mockRejectedValue(new SyntaxError('invalid json')),
        } as unknown as Response);

        await expect(identityApi.verifyOtp({ challengeId: 'challenge-1', code: '001234' }))
            .rejects.toMatchObject({
                statusCode: 200,
                message: 'No se pudo verificar el código. Inténtalo de nuevo.',
            });
    });
});