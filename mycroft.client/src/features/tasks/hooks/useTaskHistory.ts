import { useQuery } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { taskHistoryApi } from '../services/taskHistoryApi';
import { TasksApiError } from '../services/tasksApi';

/** Loads history events for the requested task and current session. */
export function useTaskHistory(taskId: string | undefined) {
    const { accessToken } = useAuthSession();

    return useQuery({
        queryKey: ['task-history', accessToken, taskId],
        queryFn: ({ signal }) => {
            if (accessToken === null || taskId === undefined) {
                throw new TasksApiError(0, 'Se requiere una sesión para cargar el historial.');
            }

            return taskHistoryApi.getTaskHistory(accessToken, taskId, signal);
        },
        enabled: accessToken !== null && taskId !== undefined,
    });
}