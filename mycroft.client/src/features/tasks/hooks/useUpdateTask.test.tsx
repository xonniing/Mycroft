import { useEffect, type PropsWithChildren } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { act, renderHook, waitFor } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import type { CalendarTask } from '../../calendar/types/calendarTask';
import { useCalendarTasks } from '../../calendar/hooks/useCalendarTasks';
import { TasksApiError, tasksApi } from '../services/tasksApi';
import type { UpdateTaskRequest } from '../types/taskDto';
import { useUpdateTask } from './useUpdateTask';

const taskId = '44444444-4444-4444-8444-444444444444';
const calendarQueryKey = ['calendar-tasks', 'calendar-token', '2026-11-16', '2026-11-22', null, null, null];
const request: UpdateTaskRequest = {
    title: 'Updated task',
    description: 'Updated description',
    estimatedHours: 3,
    projectId: '11111111-1111-4111-8111-111111111111',
    status: 'InProgress',
    reason: null,
    dueDate: '2026-11-20T00:00:00',
    expectedUpdatedAt: '2026-11-14T12:00:00Z',
};
const calendarRange = { startDate: '2026-11-16', endDate: '2026-11-22' };
const calendarTask: CalendarTask = {
    id: taskId,
    title: 'Calendar task',
    status: 'InProgress',
    dueDate: '2026-11-18T16:45:00',
    updatedAt: '2026-11-14T12:00:00Z',
    canReschedule: true,
};

describe('useUpdateTask', () => {
    afterEach(() => vi.restoreAllMocks());

    it('invalidates the active calendar range after a successful update', async () => {
        const queryClient = createQueryClient();
        const fetchMock = vi.spyOn(globalThis, 'fetch')
            .mockResolvedValueOnce(createResponse([calendarTask]))
            .mockResolvedValueOnce(createResponse([{ ...calendarTask, dueDate: '2026-11-20T16:45:00' }]));
        vi.spyOn(tasksApi, 'updateTask').mockResolvedValue(undefined);
        const { result } = renderHook(() => ({
            update: useUpdateTask(),
            calendar: useCalendarTasks(calendarRange, {}),
        }), { wrapper: createWrapper(queryClient) });

        await waitFor(() => expect(result.current.calendar.data).toEqual([calendarTask]));
        expect(fetchMock).toHaveBeenCalledOnce();

        await act(async () => result.current.update.mutateAsync({ taskId, request }));

        await waitFor(() => expect(result.current.calendar.data?.[0].dueDate).toBe('2026-11-20T16:45:00'));
        expect(fetchMock).toHaveBeenCalledTimes(2);
        expect(queryClient.getQueryState(calendarQueryKey)?.isInvalidated).toBe(false);
    });

    it('does not invalidate the calendar when the update fails', async () => {
        const queryClient = createQueryClient();
        const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(createResponse([calendarTask]));
        vi.spyOn(tasksApi, 'updateTask').mockRejectedValue(new TasksApiError(500, 'Update failed'));
        const { result } = renderHook(() => ({
            update: useUpdateTask(),
            calendar: useCalendarTasks(calendarRange, {}),
        }), { wrapper: createWrapper(queryClient) });

        await waitFor(() => expect(result.current.calendar.data).toEqual([calendarTask]));

        await act(async () => {
            await expect(result.current.update.mutateAsync({ taskId, request })).rejects.toMatchObject({ statusCode: 500 });
        });

        expect(queryClient.getQueryState(calendarQueryKey)?.isInvalidated).toBe(false);
        expect(fetchMock).toHaveBeenCalledOnce();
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

function createResponse(body: unknown): Response {
    return {
        ok: true,
        status: 200,
        json: async () => body,
    } as Response;
}