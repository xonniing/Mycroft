import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { tasksApi, TasksApiError } from '../services/tasksApi';
import type { UpdateTaskRequest } from '../types/taskDto';

interface UpdateTaskVariables {
    taskId: string;
    request: UpdateTaskRequest;
}

/** Updates a task and refreshes the affected task, history, and Home activity caches. */
export function useUpdateTask() {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();

    return useMutation<void, TasksApiError, UpdateTaskVariables>({
        mutationFn: ({ taskId, request }) => {
            if (accessToken === null) {
                throw new TasksApiError(0, 'Se requiere una sesión para actualizar la tarea.');
            }

            return tasksApi.updateTask(accessToken, taskId, request);
        },
        onSuccess: async (_data, { taskId }) => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: ['tasks'] }),
                queryClient.invalidateQueries({ queryKey: ['task-kanban', accessToken] }),
                queryClient.invalidateQueries({ queryKey: ['task-for-edit', accessToken, taskId] }),
                queryClient.invalidateQueries({ queryKey: ['task-history', accessToken, taskId] }),
                queryClient.invalidateQueries({ queryKey: ['dashboard-activity'] }),
                queryClient.invalidateQueries({ queryKey: ['calendar-tasks'] }),
            ]);
        },
    });
}