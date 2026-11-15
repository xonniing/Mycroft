import { useQuery } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { tasksApi, TasksApiError } from '../services/tasksApi';
import type { TaskForEditResponse } from '../types/taskDto';

/** Loads current task details for an authenticated edit form. */
export function useTaskForEdit(taskId: string | undefined) {
    const { accessToken } = useAuthSession();

    return useQuery<TaskForEditResponse, TasksApiError>({
        queryKey: ['task-for-edit', accessToken, taskId],
        queryFn: ({ signal }) => {
            if (accessToken === null || taskId === undefined) {
                throw new TasksApiError(0, 'Se requiere una sesión para cargar la tarea.');
            }

            return tasksApi.getTaskForEdit(accessToken, taskId, signal);
        },
        enabled: accessToken !== null && taskId !== undefined,
    });
}