import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { tasksApi } from '../services/tasksApi';
import type { CreateTaskRequest } from '../types/taskDto';

/** Creates a task and invalidates cached task lists after success. */
export function useCreateTask() {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: (request: CreateTaskRequest) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para crear la tarea.');
            }

            return tasksApi.createTask(accessToken, request);
        },
        onSuccess: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: ['tasks'] }),
                queryClient.invalidateQueries({ queryKey: ['calendar-tasks'] }),
            ]);
        },
    });
}