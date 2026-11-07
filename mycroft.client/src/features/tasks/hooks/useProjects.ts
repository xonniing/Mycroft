import { useQuery } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { tasksApi } from '../services/tasksApi';

/** Loads the projects available in the authenticated organization. */
export function useProjects() {
    const { accessToken } = useAuthSession();

    return useQuery({
        queryKey: ['projects', accessToken],
        queryFn: ({ signal }) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para cargar los proyectos.');
            }

            return tasksApi.getProjects(accessToken, signal);
        },
        enabled: accessToken !== null,
    });
}