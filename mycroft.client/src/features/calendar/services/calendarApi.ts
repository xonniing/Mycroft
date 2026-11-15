import type { CalendarDateRange, CalendarTask, CalendarTaskFilters } from '../types/calendarTask';
import { TASK_STATUSES } from '../../tasks/types/taskDto';

const CALENDAR_TASKS_PATH = '/api/v1/calendar/tasks';

interface ProblemDetailsPayload {
    title?: unknown;
    detail?: unknown;
}

/** An HTTP error returned by the calendar API. */
export class CalendarApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'CalendarApiError';
    }
}

function isCalendarTask(value: unknown): value is CalendarTask {
    if (typeof value !== 'object' || value === null || Array.isArray(value)) return false;

    const task = value as Record<string, unknown>;
    return typeof task.id === 'string'
        && typeof task.title === 'string'
        && typeof task.status === 'string'
        && TASK_STATUSES.includes(task.status as CalendarTask['status'])
        && typeof task.dueDate === 'string'
        && (task.updatedAt === null || typeof task.updatedAt === 'string')
        && typeof task.canReschedule === 'boolean';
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

/** Requests calendar tasks for the requested interval and filters. */
export async function getCalendarTasks(
    accessToken: string,
    range: CalendarDateRange,
    filters: CalendarTaskFilters,
    signal?: AbortSignal,
): Promise<CalendarTask[]> {
    const query = new URLSearchParams({
        startDate: range.startDate,
        endDate: range.endDate,
    });
    if (filters.status !== undefined) query.set('status', filters.status);
    if (filters.assigneeId !== undefined) query.set('assigneeId', filters.assigneeId);
    if (filters.projectId !== undefined) query.set('projectId', filters.projectId);

    let response: Response;
    try {
        response = await fetch(`${CALENDAR_TASKS_PATH}?${query.toString()}`, {
            headers: { Authorization: `Bearer ${accessToken}` },
            signal,
        });
    } catch (error: unknown) {
        if (error instanceof Error && error.name === 'AbortError') throw error;
        throw new CalendarApiError(0, 'No se pudieron cargar las tareas del calendario.');
    }

    if (!response.ok) {
        let payload: unknown = null;
        try {
            payload = await response.json();
        } catch {
            payload = null;
        }

        throw new CalendarApiError(
            response.status,
            getErrorMessage(payload, 'No se pudieron cargar las tareas del calendario.'),
        );
    }

    try {
        const payload: unknown = await response.json();
        if (!Array.isArray(payload) || !payload.every(isCalendarTask)) {
            throw new CalendarApiError(response.status, 'La respuesta del calendario no es válida.');
        }

        return payload;
    } catch (error: unknown) {
        if (error instanceof CalendarApiError) throw error;
        throw new CalendarApiError(response.status, 'La respuesta del calendario no es válida.');
    }
}