import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { projectsApi } from './projectsApi';

const fetchMock = vi.fn<typeof fetch>();
const projectId = '11111111-1111-4111-8111-111111111111';

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

describe('projectsApi', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('loads projects using the authenticated GET contract', async () => {
        const projects = [{ id: projectId, name: 'Project' }];
        fetchMock.mockResolvedValue(createResponse(200, projects));

        await expect(projectsApi.getProjects('session-token')).resolves.toEqual(projects);

        const [path, request] = fetchMock.mock.calls[0];
        expect(path).toBe('/api/v1/projects');
        expect(new Headers(request?.headers).get('Authorization')).toBe('Bearer session-token');
    });

    it('creates a project with only its name and returns the GUID', async () => {
        fetchMock.mockResolvedValue(createResponse(201, { id: projectId }));

        await expect(projectsApi.createProject('session-token', { name: 'Project' }))
            .resolves.toEqual({ id: projectId });

        const [, request] = fetchMock.mock.calls[0];
        expect(request?.method).toBe('POST');
        expect(request?.body).toBe(JSON.stringify({ name: 'Project' }));
    });

    it('renames and deletes a project using its GUID route', async () => {
        fetchMock.mockResolvedValue(createResponse(204, null));

        await projectsApi.updateProject('session-token', projectId, { name: 'Renamed project' });
        await projectsApi.deleteProject('session-token', projectId);

        expect(fetchMock.mock.calls[0][0]).toBe(`/api/v1/projects/${projectId}`);
        expect(fetchMock.mock.calls[0][1]?.method).toBe('PUT');
        expect(fetchMock.mock.calls[0][1]?.body).toBe(JSON.stringify({ name: 'Renamed project' }));
        expect(fetchMock.mock.calls[1][0]).toBe(`/api/v1/projects/${projectId}`);
        expect(fetchMock.mock.calls[1][1]?.method).toBe('DELETE');
    });

    it('preserves API status and problem detail on errors', async () => {
        fetchMock.mockResolvedValue(createResponse(403, { detail: 'Forbidden.' }));

        await expect(projectsApi.deleteProject('session-token', projectId))
            .rejects.toMatchObject({ statusCode: 403, message: 'Forbidden.' });
    });
});