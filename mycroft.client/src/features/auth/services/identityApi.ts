import type {
    AuthenticationResponse,
    LoginRequest,
    OtpChallengeResponse,
    ResendOtpRequest,
    VerifyOtpRequest,
} from '../types/auth';

const IDENTITY_PATH = '/api/v1/identity';
const UNAUTHORIZED_MESSAGE = 'Usuario no autorizado';

export class IdentityApiError extends Error {
    readonly statusCode: number;

    constructor(
        statusCode: number,
        message: string,
    ) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'IdentityApiError';
    }
}

async function post<TRequest, TResponse>(
    path: string,
    request: TRequest,
    unavailableMessage: string,
): Promise<TResponse> {
    let response: Response;

    try {
        response = await fetch(`${IDENTITY_PATH}/${path}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(request),
        });
    } catch {
        throw new IdentityApiError(0, unavailableMessage);
    }

    if (!response.ok) {
        const message = response.status === 401 ? UNAUTHORIZED_MESSAGE : unavailableMessage;
        throw new IdentityApiError(response.status, message);
    }

    try {
        return (await response.json()) as TResponse;
    } catch {
        throw new IdentityApiError(response.status, unavailableMessage);
    }
}

export const identityApi = {
    /** Starts login and returns an OTP challenge without an access token. */
    login(request: LoginRequest): Promise<OtpChallengeResponse> {
        return post('login', request, 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
    },

    /** Verifies an OTP and returns the resulting in-memory access token. */
    verifyOtp(request: VerifyOtpRequest): Promise<AuthenticationResponse> {
        return post('otp/verify', request, 'No se pudo verificar el código. Inténtalo de nuevo.');
    },

    /** Requests a replacement OTP for the current challenge. */
    resendOtp(request: ResendOtpRequest): Promise<OtpChallengeResponse> {
        return post('otp/resend', request, 'No se pudo enviar un nuevo código. Inténtalo más tarde.');
    },
};