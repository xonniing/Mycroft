import type {
    ChangeTaskStatusRequest,
    CreateTaskRequest,
    TaskListFilters,
    TaskListResponse,
    TaskForEditResponse,
    RescheduleTaskDueDateRequest,
    UpdateTaskRequest,
} from '../types/taskDto';

const TASKS_PATH = '/api/v1/tasks';
const TASK_TRASH_PATH = '/api/v1/TaskTrash';
const REQUEST_TIMEOUT_MS = 15_000;

export type ValidationErrors = Record<string, string[]>;

export class TasksApiError extends Error {
    readonly statusCode: number;
    readonly validationErrors: ValidationErrors | null;

    constructor(statusCode: number, message: string, validationErrors: ValidationErrors | null = null) {
        super(message);
        this.statusCode = statusCode;
        this.validationErrors = validationErrors;
        this.name = 'TasksApiError';
    }
}

interface ProblemDetailsPayload {
    title?: unknown;
    detail?: unknown;
    errors?: unknown;
}

function parseValidationErrors(value: unknown): ValidationErrors | null {
    if (typeof value !== 'object' || value === null || Array.isArray(value)) {
        return null;
    }

    const errors: ValidationErrors = {};
    for (const [field, messages] of Object.entries(value)) {
        if (Array.isArray(messages) && messages.every(message => typeof message === 'string')) {
            errors[field] = messages;
        }
    }

    return Object.keys(errors).length === 0 ? null : errors;
}

function getErrorDetails(payload: unknown, fallback: string): {
    message: string;
    validationErrors: ValidationErrors | null;
} {
    if (typeof payload !== 'object' || payload === null || Array.isArray(payload)) {
        return { message: fallback, validationErrors: null };
    }

    const problem = payload as ProblemDetailsPayload;
    const message = typeof problem.detail === 'string'
        ? problem.detail
        : typeof problem.title === 'string'
            ? problem.title
            : fallback;

    return {
        message,
        validationErrors: parseValidationErrors(problem.errors),
    };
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

            const details = getErrorDetails(payload, fallbackMessage);
            throw new TasksApiError(response.status, details.message, details.validationErrors);
        }

        if (response.status !== expectedStatus) {
            throw new TasksApiError(response.status, 'La respuesta de tareas no es válida.');
        }

        if (response.status === 204) {
            return undefined as TResponse;
        }

        try {
            return await response.json() as TResponse;
        } catch {
            throw new TasksApiError(response.status, 'La respuesta de tareas no es válida.');
        }
    } catch (error: unknown) {
        if (error instanceof TasksApiError) {
            throw error;
        }

        throw new TasksApiError(0, fallbackMessage);
    } finally {
        clearTimeout(timeoutId);
    }
}

function toTaskSearchParams(filters: TaskListFilters): URLSearchParams {
    const params = new URLSearchParams();
    if (filters.status !== undefined) params.set('status', filters.status);
    if (filters.assigneeId !== undefined) params.set('assigneeId', filters.assigneeId);
    if (filters.projectId !== undefined) params.set('projectId', filters.projectId);
    params.set('page', String(Math.max(filters.page ?? 1, 1)));
    params.set('pageSize', String(Math.min(Math.max(filters.pageSize ?? 50, 1), 50)));
    if (filters.sortBy !== undefined) params.set('sortBy', filters.sortBy);
    if (filters.sortDirection !== undefined) params.set('sortDirection', filters.sortDirection);
    return params;
}

export const tasksApi = {
    /** Loads a tenant-scoped task page using the approved filter query parameters. */
    getTasks(
        accessToken: string,
        filters: TaskListFilters,
        signal?: AbortSignal,
    ): Promise<TaskListResponse> {
        const query = toTaskSearchParams(filters);
        return request(
            `${TASKS_PATH}?${query.toString()}`,
            accessToken,
            'No se pudieron cargar las tareas.',
            200,
            {},
            signal,
        );
    },

    /** Loads the authenticated edit details for one task. */
    getTaskForEdit(
        accessToken: string,
        taskId: string,
        signal?: AbortSignal,
    ): Promise<TaskForEditResponse> {
        return request(
            `${TASKS_PATH}/${encodeURIComponent(taskId)}`,
            accessToken,
            'No se pudo cargar la tarea para editarla.',
            200,
            {},
            signal,
        );
    },

    /** Updates an authenticated task using its expected concurrency timestamp. */
    updateTask(
        accessToken: string,
        taskId: string,
        update: UpdateTaskRequest,
    ): Promise<void> {
        return request<void>(
            `${TASKS_PATH}/${encodeURIComponent(taskId)}`,
            accessToken,
            'No se pudo actualizar la tarea.',
            204,
            {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(update),
            },
        );
    },

    /** Reschedules a task due date using its expected concurrency timestamp. */
    rescheduleTaskDueDate(
        accessToken: string,
        taskId: string,
        requestBody: RescheduleTaskDueDateRequest,
    ): Promise<void> {
        return request<void>(
            `${TASKS_PATH}/${encodeURIComponent(taskId)}/due-date`,
            accessToken,
            'Error al guardar',
            204,
            {
                method: 'PATCH',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(requestBody),
            },
        );
    },

    /** Changes a task status using the approved request and 204 response contract. */
    changeTaskStatus(
        accessToken: string,
        taskId: string,
        requestBody: ChangeTaskStatusRequest,
    ): Promise<void> {
        return request<void>(
            `${TASKS_PATH}/${encodeURIComponent(taskId)}/status`,
            accessToken,
            'No se pudo cambiar el estado de la tarea.',
            204,
            {
                method: 'PATCH',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(requestBody),
            },
        );
    },

    /** Moves a task to the trash using the approved 204 response contract. */
    deleteTask(accessToken: string, taskId: string): Promise<void> {
        return request<void>(
            `${TASK_TRASH_PATH}/${encodeURIComponent(taskId)}`,
            accessToken,
            'No se pudo eliminar la tarea.',
            204,
            { method: 'DELETE' },
            undefined,
        );
    },

    /** Creates a task using only the fields accepted by the API contract. */
    createTask(accessToken: string, task: CreateTaskRequest): Promise<{ id: string }> {
        return request(
            TASKS_PATH,
            accessToken,
            'No se pudo crear la tarea.',
            201,
            {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(task),
            },
        );
    },
};