import { useEffect, type PropsWithChildren } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { act, renderHook, waitFor } from '@testing-library/react';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { useTimeTracking } from './useTimeTracking';

const fetchMock = vi.fn<typeof fetch>();

describe('useTimeTracking monthly summary', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
        fetchMock.mockImplementation(async input => createResponseFor(String(input)));
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('derives the initial month from server time zone when UTC and local dates differ', async () => {
        const queryClient = createQueryClient();
        const { result } = renderHook(() => useTimeTracking(''), { wrapper: createWrapper(queryClient) });

        await waitFor(() => expect(result.current.monthlySummaryQuery.isSuccess).toBe(true));

        expect(fetchMock.mock.calls.map(([url]) => String(url))).toContain(
            '/api/v1/time-entries/monthly?year=2026&month=12',
        );
        expect(fetchMock.mock.calls.map(([url]) => String(url)).filter(url => url.includes('/daily?')))
            .toHaveLength(0);
        expect(getMonthlyRequestCount()).toBe(1);
    });

    it('loads the selected month using a separate query-cache entry', async () => {
        const queryClient = createQueryClient();
        const { result, rerender } = renderHook(
            ({ month }: { month: string }) => useTimeTracking('', month),
            { initialProps: { month: '2026-11' }, wrapper: createWrapper(queryClient) },
        );

        await waitFor(() => expect(result.current.monthlySummaryQuery.isSuccess).toBe(true));
        rerender({ month: '2026-10' });
        await waitFor(() => expect(result.current.monthlySummaryQuery.data).toEqual([]));

        const monthlyUrls = fetchMock.mock.calls
            .map(([url]) => String(url))
            .filter(url => url.includes('/monthly?'));
        expect(monthlyUrls).toEqual([
            '/api/v1/time-entries/monthly?year=2026&month=11',
            '/api/v1/time-entries/monthly?year=2026&month=10',
        ]);
    });

    it('invalidates the monthly summary after time entry and absence mutations', async () => {
        const queryClient = createQueryClient();
        const { result } = renderHook(
            () => useTimeTracking('', '2026-11'),
            { wrapper: createWrapper(queryClient) },
        );

        await waitFor(() => expect(result.current.monthlySummaryQuery.isSuccess).toBe(true));
        await act(async () => {
            await result.current.createTimeEntryMutation.mutateAsync({
                taskId: '11111111-1111-4111-8111-111111111111',
                startTime: '2026-11-20T09:00',
                endTime: '2026-11-20T10:00',
            });
        });
        await waitFor(() => expect(getMonthlyRequestCount()).toBe(2));

        await act(async () => {
            await result.current.createAbsenceMutation.mutateAsync({
                startDate: '2026-11-24',
                endDate: '2026-11-25',
                absenceType: 'Vacation',
            });
        });
        await waitFor(() => expect(getMonthlyRequestCount()).toBe(3));
    });

    it('aborts the monthly HTTP request when its query is unmounted', async () => {
        let monthlySignal: AbortSignal | undefined;
        fetchMock.mockImplementation(async (input, init) => {
            if (String(input).includes('/monthly?')) {
                monthlySignal = init?.signal as AbortSignal;
                return new Promise<Response>(() => undefined);
            }

            return createResponseFor(String(input));
        });
        const { unmount } = renderHook(
            () => useTimeTracking('', '2026-11'),
            { wrapper: createWrapper(createQueryClient()) },
        );

        await waitFor(() => expect(monthlySignal).toBeDefined());
        unmount();
        await waitFor(() => expect(monthlySignal?.aborted).toBe(true));
    });

    function getMonthlyRequestCount(): number {
        return fetchMock.mock.calls.filter(([url]) => String(url).includes('/monthly?')).length;
    }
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
    useEffect(() => setAccessToken('tracking-token'), [setAccessToken]);
    return children;
}

function createQueryClient(): QueryClient {
    return new QueryClient({ defaultOptions: { queries: { retry: false } } });
}

function createResponseFor(url: string): Response {
    if (url.endsWith('/context')) {
        return createResponse({ timeZoneId: 'Pacific/Auckland', serverNowUtc: '2026-11-30T12:30:00Z' });
    }
    if (url.endsWith('/eligible-tasks')) return createResponse([]);
    if (url.includes('/monthly?')) return createResponse([]);
    return createResponse({ id: 'created-id' }, 201);
}

function createResponse(body: unknown, status = 200): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: async () => body,
    } as Response;
}