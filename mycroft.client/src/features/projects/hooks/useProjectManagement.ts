import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { projectsApi } from '../services/projectsApi';
import type { CreateProjectRequest, UpdateProjectRequest } from '../types/projectDto';

function getProjectsQueryKey(accessToken: string | null) {
    return ['projects', accessToken] as const;
}

/** Loads projects for the authenticated organization using the shared selector cache. */
export function useProjectList() {
    const { accessToken } = useAuthSession();

    return useQuery({
        queryKey: getProjectsQueryKey(accessToken),
        queryFn: ({ signal }) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para cargar los proyectos.');
            }

            return projectsApi.getProjects(accessToken, signal);
        },
        enabled: accessToken !== null,
    });
}

/** Provides project queries and mutations for the management screen. */
export function useProjectManagement() {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();
    const projectsQuery = useProjectList();

    function requireAccessToken(): string {
        if (accessToken === null) {
            throw new Error('Se requiere una sesión para gestionar proyectos.');
        }

        return accessToken;
    }

    const createProject = useMutation({
        mutationFn: (project: CreateProjectRequest) => projectsApi.createProject(requireAccessToken(), project),
        onSuccess: async () => {
            await queryClient.invalidateQueries({ queryKey: getProjectsQueryKey(accessToken) });
        },
    });
    const updateProject = useMutation({
        mutationFn: ({ projectId, project }: { projectId: string; project: UpdateProjectRequest }) =>
            projectsApi.updateProject(requireAccessToken(), projectId, project),
        onSuccess: async () => {
            await queryClient.invalidateQueries({ queryKey: getProjectsQueryKey(accessToken) });
        },
    });
    const deleteProject = useMutation({
        mutationFn: (projectId: string) => projectsApi.deleteProject(requireAccessToken(), projectId),
        onSuccess: async () => {
            await queryClient.invalidateQueries({ queryKey: getProjectsQueryKey(accessToken) });
        },
    });

    return { projectsQuery, createProject, updateProject, deleteProject };
}