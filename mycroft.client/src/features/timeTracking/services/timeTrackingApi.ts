import type {
    CreateTimeEntryRequest,
    CreateUserAbsenceRequest,
    DailyTimeSummary,
    MonthlyTimeSummary,
    TimeContext,
    TimeEntry,
    TrackingTask,
    UserAbsence,
} from '../types/timeEntry';

const TIME_ENTRIES_PATH = '/api/v1/time-entries';
const USER_ABSENCES_PATH = '/api/v1/user-absences';

/** An HTTP or transport error returned by the time tracking API. */
export class TimeTrackingApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'TimeTrackingApiError';
    }
}

function isRecord(value: unknown): value is Record<string, unknown> {
    return typeof value === 'object' && value !== null && !Array.isArray(value);
}

function getErrorMessage(payload: unknown, fallback: string): string {
    if (!isRecord(payload)) return fallback;

    if (typeof payload.detail === 'string') return payload.detail;
    if (typeof payload.title === 'string') return payload.title;
    if (isRecord(payload.errors)) {
        const messages = Object.values(payload.errors).flatMap(value =>
            Array.isArray(value) ? value.filter((message): message is string => typeof message === 'string') : [],
        );
        if (messages.length > 0) return messages.join(' ');
    }

    return fallback;
}

async function request<T>(
    path: string,
    accessToken: string,
    fallback: string,
    init: RequestInit = {},
    signal?: AbortSignal,
): Promise<T> {
    let response: Response;
    try {
        response = await fetch(path, {
            ...init,
            headers: {
                Authorization: `Bearer ${accessToken}`,
                ...(init.body === undefined ? {} : { 'Content-Type': 'application/json' }),
                ...init.headers,
            },
            signal,
        });
    } catch (error: unknown) {
        if (error instanceof Error && error.name === 'AbortError') throw error;
        throw new TimeTrackingApiError(0, fallback);
    }

    let payload: unknown = null;
    if (response.status !== 204) {
        try {
            payload = await response.json();
        } catch {
            payload = null;
        }
    }

    if (!response.ok) {
        throw new TimeTrackingApiError(response.status, getErrorMessage(payload, fallback));
    }

    return payload as T;
}

export const timeTrackingApi = {
    /** Gets the server's configured time zone and current UTC instant. */
    getTimeContext(accessToken: string, signal?: AbortSignal): Promise<TimeContext> {
        return request(`${TIME_ENTRIES_PATH}/context`, accessToken, 'No se pudo cargar la hora del servidor.', {}, signal);
    },

    /** Gets eligible tasks for the authenticated organization. */
    getEligibleTasks(accessToken: string, signal?: AbortSignal): Promise<TrackingTask[]> {
        return request(
            `${TIME_ENTRIES_PATH}/eligible-tasks`,
            accessToken,
            'No se pudieron cargar las tareas elegibles.',
            {},
            signal,
        );
    },

    /** Creates a time entry using local wall-clock values without applying the browser time zone. */
    createTimeEntry(accessToken: string, body: CreateTimeEntryRequest): Promise<TimeEntry> {
        return request(
            TIME_ENTRIES_PATH,
            accessToken,
            'No se pudo registrar la imputación.',
            { method: 'POST', body: JSON.stringify(body) },
        );
    },

    /** Gets the authenticated user's summary for a local calendar date. */
    getDailySummary(accessToken: string, localDate: string, signal?: AbortSignal): Promise<DailyTimeSummary> {
        const query = new URLSearchParams({ date: localDate });
        return request(
            `${TIME_ENTRIES_PATH}/daily?${query.toString()}`,
            accessToken,
            'No se pudo cargar el resumen diario.',
            {},
            signal,
        );
    },

    /** Gets the authenticated user's summary for a local calendar month. */
    getMonthlySummary(
        accessToken: string,
        year: number,
        month: number,
        signal?: AbortSignal,
    ): Promise<MonthlyTimeSummary[]> {
        const query = new URLSearchParams({ year: String(year), month: String(month) });
        return request(
            `${TIME_ENTRIES_PATH}/monthly?${query.toString()}`,
            accessToken,
            'No se pudo cargar el resumen mensual.',
            {},
            signal,
        );
    },

    /** Creates an inclusive absence range for the authenticated user. */
    createAbsence(accessToken: string, body: CreateUserAbsenceRequest): Promise<UserAbsence> {
        return request(
            USER_ABSENCES_PATH,
            accessToken,
            'No se pudo registrar la ausencia.',
            { method: 'POST', body: JSON.stringify(body) },
        );
    },
};