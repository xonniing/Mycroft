import { useQuery } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { tasksApi } from '../services/tasksApi';
import type { TaskListFilters } from '../types/taskDto';

/** Loads tasks for the current session and exact filter/page/sort state. */
export function useTasks(filters: TaskListFilters, enabled = true) {
    const { accessToken } = useAuthSession();

    return useQuery({
        queryKey: [
            'tasks',
            accessToken,
            filters.status ?? null,
            filters.assigneeId ?? null,
            filters.projectId ?? null,
            filters.page ?? 1,
            filters.pageSize ?? 50,
            filters.sortBy ?? 'title',
            filters.sortDirection ?? 'asc',
        ],
        queryFn: ({ signal }) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para cargar las tareas.');
            }

            return tasksApi.getTasks(accessToken, filters, signal);
        },
        enabled: accessToken !== null && enabled,
    });
}