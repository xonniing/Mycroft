import type {
    CreateProjectRequest,
    CreateProjectResponse,
    ProjectDto,
    UpdateProjectRequest,
} from '../types/projectDto';

const PROJECTS_PATH = '/api/v1/projects';
const REQUEST_TIMEOUT_MS = 15_000;

export class ProjectsApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'ProjectsApiError';
    }
}

interface ProblemDetailsPayload {
    title?: unknown;
    detail?: unknown;
}

function getErrorMessage(payload: unknown, fallback: string): string {
    if (typeof payload !== 'object' || payload === null || Array.isArray(payload)) {
        return fallback;
    }

    const problem = payload as ProblemDetailsPayload;
    return typeof problem.detail === 'string'
        ? problem.detail
        : typeof problem.title === 'string'
            ? problem.title
            : fallback;
}

async function request<TResponse>(
    path: string,
    accessToken: string,
    fallbackMessage: string,
    expectedStatus: number,
    init: RequestInit = {},
    signal?: AbortSignal,
): Promise<TResponse> {
    const timeoutController = new AbortController();
    const timeoutId = setTimeout(() => timeoutController.abort(), REQUEST_TIMEOUT_MS);
    const requestSignal = signal === undefined
        ? timeoutController.signal
        : AbortSignal.any([signal, timeoutController.signal]);

    try {
        const headers = new Headers(init.headers);
        headers.set('Authorization', `Bearer ${accessToken}`);

        const response = await fetch(path, {
            ...init,
            headers,
            signal: requestSignal,
        });

        if (!response.ok) {
            let payload: unknown = null;
            try {
                payload = await response.json();
            } catch {
                payload = null;
            }

            throw new ProjectsApiError(response.status, getErrorMessage(payload, fallbackMessage));
        }

        if (response.status !== expectedStatus) {
            throw new ProjectsApiError(response.status, fallbackMessage);
        }

        if (response.status === 204) {
            return undefined as TResponse;
        }

        try {
            return await response.json() as TResponse;
        } catch {
            throw new ProjectsApiError(response.status, fallbackMessage);
        }
    } catch (error: unknown) {
        if (error instanceof ProjectsApiError) {
            throw error;
        }

        throw new ProjectsApiError(0, fallbackMessage);
    } finally {
        clearTimeout(timeoutId);
    }
}

export const projectsApi = {
    /** Loads projects available to the authenticated organization. */
    getProjects(accessToken: string, signal?: AbortSignal): Promise<ProjectDto[]> {
        return request(
            PROJECTS_PATH,
            accessToken,
            'No se pudieron cargar los proyectos.',
            200,
            {},
            signal,
        );
    },

    /** Creates a project with only the user-supplied name. */
    createProject(accessToken: string, project: CreateProjectRequest): Promise<CreateProjectResponse> {
        return request(
            PROJECTS_PATH,
            accessToken,
            'No se pudo crear el proyecto.',
            201,
            {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(project),
            },
        );
    },

    /** Renames a project using only the new name. */
    updateProject(
        accessToken: string,
        projectId: string,
        project: UpdateProjectRequest,
    ): Promise<void> {
        return request<void>(
            `${PROJECTS_PATH}/${encodeURIComponent(projectId)}`,
            accessToken,
            'No se pudo actualizar el proyecto.',
            204,
            {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(project),
            },
        );
    },

    /** Soft-deletes a project without deleting its related history. */
    deleteProject(accessToken: string, projectId: string): Promise<void> {
        return request<void>(
            `${PROJECTS_PATH}/${encodeURIComponent(projectId)}`,
            accessToken,
            'No se pudo eliminar el proyecto.',
            204,
            { method: 'DELETE' },
        );
    },
};