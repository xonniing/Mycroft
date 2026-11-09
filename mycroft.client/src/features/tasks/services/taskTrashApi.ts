import type { TaskTrashListResponse } from '../types/trashTaskDto';

const TASK_TRASH_PATH = '/api/v1/TaskTrash';
const REQUEST_TIMEOUT_MS = 15_000;

interface ProblemDetailsPayload {
    title?: unknown;
    detail?: unknown;
}

export class TaskTrashApiError extends Error {
    readonly statusCode: number | null;

    constructor(statusCode: number | null, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'TaskTrashApiError';
    }
}

function getErrorMessage(payload: unknown, fallback: string): string {
    if (typeof payload !== 'object' || payload === null || Array.isArray(payload)) {
        return fallback;
    }

    const problem = payload as ProblemDetailsPayload;
    return typeof problem.detail === 'string'
        ? problem.detail
        : typeof problem.title === 'string'
            ? problem.title
            : fallback;
}

async function request<TResponse>(
    path: string,
    accessToken: string,
    fallbackMessage: string,
    expectedStatus: number,
    init: RequestInit = {},
    signal?: AbortSignal,
): Promise<TResponse> {
    const timeoutController = new AbortController();
    const timeoutId = setTimeout(() => timeoutController.abort(), REQUEST_TIMEOUT_MS);
    const requestSignal = signal === undefined
        ? timeoutController.signal
        : AbortSignal.any([signal, timeoutController.signal]);

    try {
        const headers = new Headers(init.headers);
        headers.set('Authorization', `Bearer ${accessToken}`);

        const response = await fetch(path, {
            ...init,
            headers,
            signal: requestSignal,
        });

        if (!response.ok) {
            let payload: unknown = null;
            try {
                payload = await response.json();
            } catch {
                payload = null;
            }

            throw new TaskTrashApiError(response.status, getErrorMessage(payload, fallbackMessage));
        }

        if (response.status !== expectedStatus) {
            throw new TaskTrashApiError(response.status, fallbackMessage);
        }

        if (response.status === 204) {
            return undefined as TResponse;
        }

        try {
            return await response.json() as TResponse;
        } catch {
            throw new TaskTrashApiError(response.status, fallbackMessage);
        }
    } catch (error: unknown) {
        if (error instanceof TaskTrashApiError) {
            throw error;
        }

        throw new TaskTrashApiError(null, fallbackMessage);
    } finally {
        clearTimeout(timeoutId);
    }
}

export const taskTrashApi = {
    /** Loads the restorable tasks for the authenticated session. */
    getRestorableTasks(accessToken: string, signal?: AbortSignal): Promise<TaskTrashListResponse> {
        return request(
            TASK_TRASH_PATH,
            accessToken,
            'No se pudo cargar la papelera.',
            200,
            {},
            signal,
        );
    },

    /** Restores one task and accepts only the contract's 204 response. */
    restoreTask(accessToken: string, taskId: string): Promise<void> {
        return request<void>(
            `${TASK_TRASH_PATH}/${encodeURIComponent(taskId)}/restore`,
            accessToken,
            'No se pudo restaurar la tarea.',
            204,
            { method: 'POST' },
        );
    },
};