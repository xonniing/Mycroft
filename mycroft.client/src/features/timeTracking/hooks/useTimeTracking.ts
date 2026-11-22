import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import type { CreateTimeEntryRequest, CreateUserAbsenceRequest } from '../types/timeEntry';
import { timeTrackingApi } from '../services/timeTrackingApi';

const TIME_TRACKING_QUERY_KEY = ['time-tracking'] as const;

/** Loads time tracking data and exposes mutations for the authenticated session. */
export function useTimeTracking(localDate: string, selectedMonth?: string) {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();

    const timeContextQuery = useQuery({
        queryKey: [...TIME_TRACKING_QUERY_KEY, 'context', accessToken],
        queryFn: ({ signal }) => requireToken(accessToken, token => timeTrackingApi.getTimeContext(token, signal)),
        enabled: accessToken !== null,
    });
    const effectiveLocalDate = localDate || (
        timeContextQuery.data === undefined
            ? ''
            : formatDateInTimeZone(timeContextQuery.data.serverNowUtc, timeContextQuery.data.timeZoneId)
    );
            const effectiveMonth = selectedMonth || effectiveLocalDate.slice(0, 7);

    const eligibleTasksQuery = useQuery({
        queryKey: [...TIME_TRACKING_QUERY_KEY, 'tasks', accessToken],
        queryFn: ({ signal }) => requireToken(accessToken, token => timeTrackingApi.getEligibleTasks(token, signal)),
        enabled: accessToken !== null,
    });

    const monthlySummaryQuery = useQuery({
        queryKey: [...TIME_TRACKING_QUERY_KEY, 'monthly', accessToken, effectiveMonth],
        queryFn: ({ signal }) => {
            const [year, month] = effectiveMonth.split('-').map(Number);
            return requireToken(
                accessToken,
                token => timeTrackingApi.getMonthlySummary(token, year, month, signal),
            );
        },
        enabled: accessToken !== null && /^\d{4}-\d{2}$/.test(effectiveMonth),
    });

    const createTimeEntryMutation = useMutation({
        mutationFn: (body: CreateTimeEntryRequest) => requireToken(
            accessToken,
            token => timeTrackingApi.createTimeEntry(token, body),
        ),
        onSuccess: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: [...TIME_TRACKING_QUERY_KEY, 'monthly'] }),
            ]);
        },
    });

    const createAbsenceMutation = useMutation({
        mutationFn: (body: CreateUserAbsenceRequest) => requireToken(
            accessToken,
            token => timeTrackingApi.createAbsence(token, body),
        ),
        onSuccess: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: [...TIME_TRACKING_QUERY_KEY, 'monthly'] }),
            ]);
        },
    });

    return {
        timeContextQuery,
        eligibleTasksQuery,
        monthlySummaryQuery,
        createTimeEntryMutation,
        createAbsenceMutation,
    };
}

function requireToken<T>(accessToken: string | null, operation: (token: string) => Promise<T>): Promise<T> {
    if (accessToken === null) {
        throw new Error('Se requiere una sesión para usar el control horario.');
    }

    return operation(accessToken);
}

function formatDateInTimeZone(utcValue: string, timeZoneId: string): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
        timeZone: timeZoneId,
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
    }).formatToParts(new Date(utcValue));
    const values = Object.fromEntries(parts.map(part => [part.type, part.value]));
    return `${values.year}-${values.month}-${values.day}`;
}