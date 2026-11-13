import type {
    AuthenticationResponse,
    LoginRequest,
} from '../types/auth';

const IDENTITY_PATH = '/api/v1/identity';
const UNAUTHORIZED_MESSAGE = 'Usuario no autorizado';
const IDENTITY_REQUEST_TIMEOUT_MS = 15_000;
const LOGIN_RETRY_DELAYS_MS = [1_000, 2_000] as const;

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
    const requestBody = JSON.stringify(request);
    const abortController = new AbortController();
    const timeoutId = setTimeout(() => abortController.abort(), IDENTITY_REQUEST_TIMEOUT_MS);
    try {
        let response: Response;
        try {
            response = await fetch(`${IDENTITY_PATH}/${path}`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: requestBody,
                signal: abortController.signal,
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
            const statusCode = abortController.signal.aborted ? 0 : response.status;
            throw new IdentityApiError(statusCode, unavailableMessage);
        }
    } finally {
        clearTimeout(timeoutId);
    }
}

function isRetryableLoginError(error: unknown): error is IdentityApiError {
    return error instanceof IdentityApiError
        && (error.statusCode === 0 || (error.statusCode >= 500 && error.statusCode < 600));
}

async function loginWithRetries(request: LoginRequest): Promise<AuthenticationResponse> {
    let retryIndex = 0;

    while (true) {
        try {
            return await post('login', request, 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
        } catch (error: unknown) {
            const retryDelay = LOGIN_RETRY_DELAYS_MS[retryIndex];
            if (retryDelay === undefined || !isRetryableLoginError(error)) {
                throw error;
            }

            await new Promise<void>((resolve) => setTimeout(resolve, retryDelay));
            retryIndex += 1;
        }
    }
}

export const identityApi = {
    /** Authenticates credentials and returns the access token. */
    login(request: LoginRequest): Promise<AuthenticationResponse> {
        return loginWithRetries(request);
    },
};