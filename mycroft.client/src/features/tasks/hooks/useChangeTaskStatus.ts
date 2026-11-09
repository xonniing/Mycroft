import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { TasksApiError, tasksApi } from '../services/tasksApi';
import { TASK_STATUSES, type ChangeTaskStatusRequest, type TaskListItem, type TaskStatus } from '../types/taskDto';

interface ChangeTaskStatusVariables {
    task: TaskListItem;
    request: ChangeTaskStatusRequest;
}

interface KanbanCacheSnapshot {
    status: TaskStatus;
    data: TaskListItem[] | undefined;
}

/** Changes a task status with an optimistic Kanban update and rollback on failure. */
export function useChangeTaskStatus() {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();

    return useMutation<void, Error, ChangeTaskStatusVariables, { snapshots: KanbanCacheSnapshot[] }>({
        mutationFn: ({ task, request }) => {
            if (accessToken === null) {
                throw new TasksApiError(0, 'Se requiere una sesión para cambiar el estado de la tarea.');
            }

            return tasksApi.changeTaskStatus(accessToken, task.id, request);
        },
        onMutate: async ({ task, request }) => {
            const queryKey = (status: TaskStatus) => ['task-kanban', accessToken, status] as const;
            await Promise.all(TASK_STATUSES.map(status =>
                queryClient.cancelQueries({ queryKey: queryKey(status) }),
            ));

            const snapshots = TASK_STATUSES.map(status => ({
                status,
                data: queryClient.getQueryData<TaskListItem[]>(queryKey(status)),
            }));

            for (const snapshot of snapshots) {
                if (snapshot.data === undefined) continue;

                const nextItems = snapshot.data.filter(item => item.id !== task.id);
                if (snapshot.status === request.newStatus) {
                    nextItems.unshift({ ...task, status: request.newStatus });
                }
                queryClient.setQueryData(queryKey(snapshot.status), nextItems);
            }

            return { snapshots };
        },
        onError: (_error, _variables, context) => {
            if (context === undefined) return;

            const queryKey = (status: TaskStatus) => ['task-kanban', accessToken, status] as const;
            for (const snapshot of context.snapshots) {
                if (snapshot.data !== undefined) {
                    queryClient.setQueryData(queryKey(snapshot.status), snapshot.data);
                }
            }
        },
        onSettled: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: ['task-kanban', accessToken] }),
                queryClient.invalidateQueries({ queryKey: ['tasks'] }),
                queryClient.invalidateQueries({ queryKey: ['task-history'] }),
            ]);
        },
    });
}