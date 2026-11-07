import type {
    ActivityItemResponse,
    DashboardSummaryResponse,
} from '../types/dashboardDto';

const DASHBOARD_PATH = '/api/v1/dashboard';
const REQUEST_TIMEOUT_MS = 15_000;

export class DashboardApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'DashboardApiError';
    }
}

async function get<TResponse>(
    path: string,
    accessToken: string,
    signal?: AbortSignal,
): Promise<TResponse> {
    const abortController = new AbortController();
    const timeoutId = setTimeout(() => abortController.abort(), REQUEST_TIMEOUT_MS);
    const requestSignal = signal === undefined
        ? abortController.signal
        : AbortSignal.any([signal, abortController.signal]);

    try {
        const response = await fetch(`${DASHBOARD_PATH}/${path}`, {
            headers: { Authorization: `Bearer ${accessToken}` },
            signal: requestSignal,
        });

        if (!response.ok) {
            throw new DashboardApiError(
                response.status,
                'No se pudieron cargar los datos del dashboard.',
            );
        }

        try {
            return await response.json() as TResponse;
        } catch {
            throw new DashboardApiError(
                response.status,
                'La respuesta del dashboard no es válida.',
            );
        }
    } catch (error: unknown) {
        if (error instanceof DashboardApiError) {
            throw error;
        }

        throw new DashboardApiError(0, 'No se pudo conectar con el dashboard.');
    } finally {
        clearTimeout(timeoutId);
    }
}

export const dashboardApi = {
    /** Loads task KPIs with the current in-memory access token. */
    getSummary(accessToken: string, signal?: AbortSignal): Promise<DashboardSummaryResponse> {
        return get('stats', accessToken, signal);
    },

    /** Loads recent activity with the current in-memory access token. */
    getActivity(accessToken: string, signal?: AbortSignal): Promise<ActivityItemResponse[]> {
        return get('activity', accessToken, signal);
    },
};