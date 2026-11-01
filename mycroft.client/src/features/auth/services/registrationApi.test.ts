import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { REGISTRATION_ERROR_MESSAGE, registrationApi } from './registrationApi';

const fetchMock = vi.fn<typeof fetch>();

function createResponse(status: number): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn(),
    } as unknown as Response;
}

describe('registrationApi', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('sends only the registration fields and accepts the 204 response without parsing a body', async () => {
        const response = createResponse(204);
        fetchMock.mockResolvedValue(response);
        const request = {
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
            password: 'Strong!Pass1',
        };

        await expect(registrationApi.register(request)).resolves.toBeUndefined();

        expect(fetchMock).toHaveBeenCalledWith('/api/v1/identity/register', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(request),
        });
        expect(response.json).not.toHaveBeenCalled();
    });

    it('maps validation responses to a generic registration error', async () => {
        fetchMock.mockResolvedValue(createResponse(400));

        await expect(registrationApi.register({ fullName: 'Ada', email: 'invalid', password: 'weak' }))
            .rejects.toMatchObject({
                name: 'RegistrationApiError',
                statusCode: 400,
                message: REGISTRATION_ERROR_MESSAGE,
            });
    });

    it('rejects successful responses other than 204', async () => {
        fetchMock.mockResolvedValue(createResponse(200));

        await expect(registrationApi.register({ fullName: 'Ada', email: 'ada@example.com', password: 'Strong!Pass1' }))
            .rejects.toMatchObject({
                name: 'RegistrationApiError',
                statusCode: 200,
                message: REGISTRATION_ERROR_MESSAGE,
            });
    });

    it('treats a 409 as a generic failure because active-email registration uses 204', async () => {
        const response = createResponse(409);
        fetchMock.mockResolvedValue(response);

        await expect(registrationApi.register({
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
            password: 'Strong!Pass1',
        })).rejects.toMatchObject({
            statusCode: 409,
            message: REGISTRATION_ERROR_MESSAGE,
        });

        expect(response.json).not.toHaveBeenCalled();
    });

    it('maps network failures to the same generic registration error', async () => {
        fetchMock.mockRejectedValue(new TypeError('network unavailable'));

        await expect(registrationApi.register({
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
            password: 'Strong!Pass1',
        })).rejects.toMatchObject({
            statusCode: 0,
            message: REGISTRATION_ERROR_MESSAGE,
        });
    });
});