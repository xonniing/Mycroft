import type {
    AuthenticationResponse,
    LoginRequest,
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
    /** Authenticates credentials and returns the access token. */
    login(request: LoginRequest): Promise<AuthenticationResponse> {
        return post('login', request, 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
    },
};