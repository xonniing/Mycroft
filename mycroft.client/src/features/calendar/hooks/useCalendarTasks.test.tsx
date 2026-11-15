import { useEffect, type PropsWithChildren } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { renderHook, waitFor } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { getCalendarTasks } from '../services/calendarApi';
import type { CalendarDateRange, CalendarTaskFilters } from '../types/calendarTask';
import { CALENDAR_TASKS_QUERY_KEY, useCalendarTasks } from './useCalendarTasks';

const range: CalendarDateRange = { startDate: '2026-11-16', endDate: '2026-11-22' };

describe('useCalendarTasks', () => {
    afterEach(() => vi.restoreAllMocks());

    it('sends the authenticated request with the visible range and explicit filters', async () => {
        const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(createResponse([]));
        const filters: CalendarTaskFilters = {
            status: 'Done',
            assigneeId: '11111111-1111-4111-8111-111111111111',
            projectId: '22222222-2222-4222-8222-222222222222',
        };
        const signal = new AbortController().signal;

        await getCalendarTasks('calendar-token', range, filters, signal);

        expect(fetchMock).toHaveBeenCalledWith(
            '/api/v1/calendar/tasks?startDate=2026-11-16&endDate=2026-11-22&status=Done&assigneeId=11111111-1111-4111-8111-111111111111&projectId=22222222-2222-4222-8222-222222222222',
            {
                headers: { Authorization: 'Bearer calendar-token' },
                signal,
            },
        );
    });

    it('uses separate query-cache entries when the requested filters change', async () => {
        vi.spyOn(globalThis, 'fetch').mockResolvedValue(createResponse([]));
        const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
        const wrapper = createWrapper(queryClient);
        const { result, rerender } = renderHook(
            ({ filters }: { filters: CalendarTaskFilters }) => useCalendarTasks(range, filters),
            { initialProps: { filters: {} }, wrapper },
        );

        await waitFor(() => expect(result.current.isSuccess).toBe(true));
        rerender({ filters: { status: 'Done' } });
        await waitFor(() => expect(queryClient.getQueryCache().findAll({
            queryKey: [...CALENDAR_TASKS_QUERY_KEY, 'calendar-token'],
        })).toHaveLength(2));

        expect(globalThis.fetch).toHaveBeenCalledTimes(2);
    });

    it('uses separate query-cache entries when the requested date range changes', async () => {
        vi.spyOn(globalThis, 'fetch').mockResolvedValue(createResponse([]));
        const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
        const wrapper = createWrapper(queryClient);
        const { result, rerender } = renderHook(
            ({ requestedRange }: { requestedRange: CalendarDateRange }) => useCalendarTasks(requestedRange, {}),
            { initialProps: { requestedRange: range }, wrapper },
        );

        await waitFor(() => expect(result.current.isSuccess).toBe(true));
        rerender({ requestedRange: { startDate: '2026-11-23', endDate: '2026-11-29' } });
        await waitFor(() => expect(queryClient.getQueryCache().findAll({
            queryKey: [...CALENDAR_TASKS_QUERY_KEY, 'calendar-token'],
        })).toHaveLength(2));

        expect(globalThis.fetch).toHaveBeenCalledTimes(2);
    });
});

function createWrapper(queryClient: QueryClient) {
    return function Wrapper({ children }: PropsWithChildren) {
        return (
            <QueryClientProvider client={queryClient}>
                <AuthSessionProvider>
                    <AuthenticatedSession>{children}</AuthenticatedSession>
                </AuthSessionProvider>
            </QueryClientProvider>
        );
    };
}

function AuthenticatedSession({ children }: PropsWithChildren) {
    const { setAccessToken } = useAuthSession();
    useEffect(() => setAccessToken('calendar-token'), [setAccessToken]);
    return children;
}

function createResponse(body: unknown): Response {
    return {
        ok: true,
        status: 200,
        json: async () => body,
    } as Response;
}