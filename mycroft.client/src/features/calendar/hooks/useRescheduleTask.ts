import { useMutation, useQueryClient, type QueryKey } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { TasksApiError, tasksApi } from '../../tasks/services/tasksApi';
import type { RescheduleTaskDueDateRequest } from '../../tasks/types/taskDto';
import { CALENDAR_TASKS_QUERY_KEY } from './useCalendarTasks';
import type { CalendarTask } from '../types/calendarTask';

interface RescheduleTaskVariables {
    taskId: string;
    targetDate: string;
    dueDateRequest: RescheduleTaskDueDateRequest;
}

interface RescheduleTaskContext {
    previousQueries: Array<[QueryKey, CalendarTask[] | undefined]>;
}

/** Reschedules a calendar task with optimistic updates and snapshot rollback. */
export function useRescheduleTask() {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();

    return useMutation<void, TasksApiError, RescheduleTaskVariables, RescheduleTaskContext>({
        mutationFn: ({ taskId, dueDateRequest }) => {
            if (accessToken === null) {
                throw new TasksApiError(0, 'Se requiere una sesión para reprogramar la tarea.');
            }

            return tasksApi.rescheduleTaskDueDate(accessToken, taskId, dueDateRequest);
        },
        onMutate: async ({ taskId, targetDate }) => {
            await queryClient.cancelQueries({ queryKey: CALENDAR_TASKS_QUERY_KEY });
            const previousQueries = queryClient.getQueriesData<CalendarTask[]>({
                queryKey: CALENDAR_TASKS_QUERY_KEY,
            });

            for (const [queryKey, cachedTasks] of previousQueries) {
                if (cachedTasks === undefined) continue;

                const startDate = typeof queryKey[2] === 'string' ? queryKey[2] : '';
                const endDate = typeof queryKey[3] === 'string' ? queryKey[3] : '';
                const isInRange = targetDate >= startDate && targetDate <= endDate;
                const optimisticTasks = cachedTasks.flatMap(task => {
                    if (task.id !== taskId) return [task];
                    if (!isInRange) return [];

                    return [{
                        ...task,
                        dueDate: `${targetDate}${task.dueDate.slice(10)}`,
                    }];
                });

                queryClient.setQueryData(queryKey, optimisticTasks);
            }

            return { previousQueries };
        },
        onError: async (error, _variables, context) => {
            context?.previousQueries.forEach(([queryKey, cachedTasks]) => {
                if (cachedTasks !== undefined) queryClient.setQueryData(queryKey, cachedTasks);
            });

            if (error.statusCode === 409) {
                await queryClient.invalidateQueries({ queryKey: CALENDAR_TASKS_QUERY_KEY });
            }
        },
        onSuccess: async () => {
            await queryClient.invalidateQueries({ queryKey: CALENDAR_TASKS_QUERY_KEY });
        },
    });
}