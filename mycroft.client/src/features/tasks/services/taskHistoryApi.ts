import { TasksApiError } from './tasksApi';
import type { TaskHistoryEvent } from '../types/taskHistory';

const TASKS_PATH = '/api/v1/tasks';
const REQUEST_TIMEOUT_MS = 15_000;

interface ProblemDetailsPayload {
    title?: unknown;
    detail?: unknown;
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

export const taskHistoryApi = {
    /** Loads task history using the authenticated task identifier. */
    async getTaskHistory(
        accessToken: string,
        taskId: string,
        signal?: AbortSignal,
    ): Promise<TaskHistoryEvent[]> {
        const fallbackMessage = 'No se pudo cargar el historial de la tarea.';
        const timeoutController = new AbortController();
        const timeoutId = setTimeout(() => timeoutController.abort(), REQUEST_TIMEOUT_MS);
        const requestSignal = signal === undefined
            ? timeoutController.signal
            : AbortSignal.any([signal, timeoutController.signal]);

        try {
            const response = await fetch(`${TASKS_PATH}/${encodeURIComponent(taskId)}/history`, {
                headers: { Authorization: `Bearer ${accessToken}` },
                signal: requestSignal,
            });

            if (!response.ok) {
                let payload: unknown = null;
                try {
                    payload = await response.json();
                } catch {
                    payload = null;
                }

                throw new TasksApiError(response.status, getErrorMessage(payload, fallbackMessage));
            }

            if (response.status !== 200) {
                throw new TasksApiError(response.status, fallbackMessage);
            }

            try {
                return await response.json() as TaskHistoryEvent[];
            } catch {
                throw new TasksApiError(response.status, fallbackMessage);
            }
        } catch (error: unknown) {
            if (error instanceof TasksApiError) throw error;
            throw new TasksApiError(0, fallbackMessage);
        } finally {
            clearTimeout(timeoutId);
        }
    },
};