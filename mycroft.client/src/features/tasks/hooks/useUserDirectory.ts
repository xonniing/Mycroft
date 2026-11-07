import { useQuery } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { userDirectoryApi } from '../services/userDirectoryApi';

const DIRECTORY_STALE_TIME_MS = 5 * 60 * 1000;

/** Loads one directory page only when the authenticated user has entered a search term. */
export function useUserDirectory(search: string, page: number) {
    const { accessToken } = useAuthSession();
    const normalizedSearch = search.trim();

    return useQuery({
        queryKey: ['user-directory', accessToken, normalizedSearch.toLocaleLowerCase(), page],
        queryFn: ({ signal }) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para buscar personas.');
            }

            return userDirectoryApi.search(accessToken, normalizedSearch, page, signal);
        },
        enabled: accessToken !== null && normalizedSearch.length > 0,
        staleTime: DIRECTORY_STALE_TIME_MS,
    });
}

/** Resolves a selected directory person by ID, including IDs restored from the URL. */
export function useUserDirectoryPerson(userId: string | null) {
    const { accessToken } = useAuthSession();

    return useQuery({
        queryKey: ['user-directory-person', accessToken, userId],
        queryFn: ({ signal }) => {
            if (accessToken === null || userId === null) {
                throw new Error('Se requiere una sesión para resolver la persona.');
            }

            return userDirectoryApi.getById(accessToken, userId, signal);
        },
        enabled: accessToken !== null && userId !== null,
        staleTime: DIRECTORY_STALE_TIME_MS,
        retry: false,
    });
}