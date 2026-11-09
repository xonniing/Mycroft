import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { taskTrashApi } from '../services/taskTrashApi';

/** Loads the current session's trash and restores tasks through the API. */
export function useTaskTrash() {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();
    const trashQuery = useQuery({
        queryKey: ['task-trash', accessToken],
        queryFn: ({ signal }) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para cargar la papelera.');
            }

            return taskTrashApi.getRestorableTasks(accessToken, signal);
        },
        enabled: accessToken !== null,
    });
    const restoreMutation = useMutation({
        mutationFn: (taskId: string) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para restaurar la tarea.');
            }

            return taskTrashApi.restoreTask(accessToken, taskId);
        },
        onSuccess: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: ['task-trash', accessToken] }),
                queryClient.invalidateQueries({ queryKey: ['tasks', accessToken] }),
            ]);
        },
    });

    return { trashQuery, restoreMutation };
}