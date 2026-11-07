import type {
    UserDirectoryItemDto,
    UserDirectorySearchResponseDto,
} from '../types/userDirectoryDto';

const DIRECTORY_PATH = '/api/v1/users/directory';
const REQUEST_TIMEOUT_MS = 15_000;

export class UserDirectoryApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'UserDirectoryApiError';
    }
}

async function get<TResponse>(
    path: string,
    accessToken: string,
    fallbackMessage: string,
    signal?: AbortSignal,
): Promise<TResponse> {
    const timeoutController = new AbortController();
    const timeoutId = setTimeout(() => timeoutController.abort(), REQUEST_TIMEOUT_MS);
    const requestSignal = signal === undefined
        ? timeoutController.signal
        : AbortSignal.any([signal, timeoutController.signal]);

    try {
        const response = await fetch(path, {
            headers: { Authorization: `Bearer ${accessToken}` },
            signal: requestSignal,
        });

        if (!response.ok) {
            throw new UserDirectoryApiError(response.status, fallbackMessage);
        }

        try {
            return await response.json() as TResponse;
        } catch {
            throw new UserDirectoryApiError(response.status, 'La respuesta del directorio no es válida.');
        }
    } catch (error: unknown) {
        if (error instanceof UserDirectoryApiError) {
            throw error;
        }

        throw new UserDirectoryApiError(0, fallbackMessage);
    } finally {
        clearTimeout(timeoutId);
    }
}

export const userDirectoryApi = {
    /** Busca una página de personas por coincidencia parcial del nombre completo. */
    search(
        accessToken: string,
        search: string,
        page: number,
        signal?: AbortSignal,
    ): Promise<UserDirectorySearchResponseDto> {
        const params = new URLSearchParams({ search, page: String(Math.max(page, 1)) });
        return get(
            `${DIRECTORY_PATH}?${params.toString()}`,
            accessToken,
            'No se pudo obtener el directorio de personas.',
            signal,
        );
    },

    /** Resuelve una persona seleccionada desde la URL sin iniciar una búsqueda por nombre. */
    getById(
        accessToken: string,
        userId: string,
        signal?: AbortSignal,
    ): Promise<UserDirectoryItemDto> {
        return get(
            `${DIRECTORY_PATH}/${encodeURIComponent(userId)}`,
            accessToken,
            'No se pudo resolver la persona seleccionada.',
            signal,
        );
    },
};