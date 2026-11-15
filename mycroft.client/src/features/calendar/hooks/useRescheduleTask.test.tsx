import { useEffect, type PropsWithChildren } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { act, renderHook, waitFor } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { TasksApiError, tasksApi } from '../../tasks/services/tasksApi';
import type { CalendarTask } from '../types/calendarTask';
import { CALENDAR_TASKS_QUERY_KEY } from './useCalendarTasks';
import { useRescheduleTask } from './useRescheduleTask';

const task: CalendarTask = {
    id: '33333333-3333-4333-8333-333333333333',
    title: 'Revisar el informe',
    status: 'InProgress',
    dueDate: '2026-11-18T16:45:00',
    updatedAt: '2026-11-14T12:00:00Z',
    canReschedule: true,
};
const targetDate = '2026-11-20';
const queryKey = [...CALENDAR_TASKS_QUERY_KEY, 'calendar-token', '2026-11-16', '2026-11-22', null, null, null];
const variables = {
    taskId: task.id,
    targetDate,
    dueDateRequest: {
        dueDate: `${targetDate}T00:00:00`,
        expectedUpdatedAt: task.updatedAt,
    },
};

describe('useRescheduleTask', () => {
    afterEach(() => vi.restoreAllMocks());

    it('saves the requested day and keeps the original due-date time', async () => {
        const queryClient = createQueryClient();
        queryClient.setQueryData(queryKey, [task]);
        const request = vi.spyOn(tasksApi, 'rescheduleTaskDueDate').mockResolvedValue(undefined);
        const { result } = renderHook(() => useRescheduleTask(), { wrapper: createWrapper(queryClient) });

        await act(async () => result.current.mutateAsync(variables));

        expect(request).toHaveBeenCalledWith('calendar-token', task.id, variables.dueDateRequest);
        expect(queryClient.getQueryData<CalendarTask[]>(queryKey)?.[0]).toMatchObject({
            ...task,
            dueDate: `${targetDate}T16:45:00`,
        });
    });

    it('updates the calendar cache optimistically while the API request is pending', async () => {
        const queryClient = createQueryClient();
        queryClient.setQueryData(queryKey, [task]);
        let resolveRequest!: () => void;
        let requestSettled = false;
        const pendingRequest = new Promise<void>(resolve => {
            resolveRequest = () => {
                requestSettled = true;
                resolve();
            };
        });
        const request = vi.spyOn(tasksApi, 'rescheduleTaskDueDate').mockReturnValue(pendingRequest);
        const { result } = renderHook(() => useRescheduleTask(), { wrapper: createWrapper(queryClient) });
        let mutationPromise!: Promise<void>;

        act(() => {
            mutationPromise = result.current.mutateAsync(variables);
        });
        await waitFor(() => expect(queryClient.getQueryData<CalendarTask[]>(queryKey)?.[0].dueDate)
            .toBe(`${targetDate}T16:45:00`));

        expect(request).toHaveBeenCalledOnce();
        expect(requestSettled).toBe(false);

        await act(async () => {
            resolveRequest();
            await mutationPromise;
        });
    });

    it('restores the original cached date after a non-conflict error', async () => {
        const queryClient = createQueryClient();
        queryClient.setQueryData(queryKey, [task]);
        vi.spyOn(tasksApi, 'rescheduleTaskDueDate').mockRejectedValue(new TasksApiError(500, 'Error al guardar'));
        const { result } = renderHook(() => useRescheduleTask(), { wrapper: createWrapper(queryClient) });

        await act(async () => {
            await expect(result.current.mutateAsync(variables)).rejects.toMatchObject({ statusCode: 500 });
        });

        expect(queryClient.getQueryData<CalendarTask[]>(queryKey)?.[0]).toEqual(task);
        expect(queryClient.getQueryState(queryKey)?.isInvalidated).toBe(false);
    });

    it('restores the cache and invalidates calendar queries after a conflict', async () => {
        const queryClient = createQueryClient();
        queryClient.setQueryData(queryKey, [task]);
        vi.spyOn(tasksApi, 'rescheduleTaskDueDate').mockRejectedValue(new TasksApiError(409, 'Conflict'));
        const { result } = renderHook(() => useRescheduleTask(), { wrapper: createWrapper(queryClient) });

        await act(async () => {
            await expect(result.current.mutateAsync(variables)).rejects.toMatchObject({ statusCode: 409 });
        });

        expect(queryClient.getQueryData<CalendarTask[]>(queryKey)?.[0]).toEqual(task);
        expect(queryClient.getQueryState(queryKey)?.isInvalidated).toBe(true);
    });
});

function createQueryClient(): QueryClient {
    return new QueryClient({ defaultOptions: { queries: { retry: false } } });
}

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