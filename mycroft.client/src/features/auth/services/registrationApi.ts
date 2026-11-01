import type { RegistrationRequest, RegistrationResult } from '../types/registration';

const REGISTRATION_PATH = '/api/v1/identity/register';
const EMAIL_ALREADY_REGISTERED_CODE = 'email_already_registered';
export const REGISTRATION_ERROR_MESSAGE = 'No se pudo completar el registro. Inténtalo de nuevo más tarde.';

export class RegistrationApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'RegistrationApiError';
    }
}

export const registrationApi = {
    /** Creates a personal account without starting an authenticated session. */
    async register(request: RegistrationRequest): Promise<RegistrationResult> {
        let response: Response;

        try {
            response = await fetch(REGISTRATION_PATH, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(request),
            });
        } catch {
            throw new RegistrationApiError(0, REGISTRATION_ERROR_MESSAGE);
        }

        if (response.status === 204) {
            return 'created';
        }

        if (response.status === 409) {
            try {
                const problemDetails: unknown = await response.json();
                if (
                    typeof problemDetails === 'object'
                    && problemDetails !== null
                    && 'code' in problemDetails
                    && problemDetails.code === EMAIL_ALREADY_REGISTERED_CODE
                ) {
                    return 'emailAlreadyRegistered';
                }
            } catch {
                throw new RegistrationApiError(response.status, REGISTRATION_ERROR_MESSAGE);
            }
        }

        throw new RegistrationApiError(response.status, REGISTRATION_ERROR_MESSAGE);
    },
};