import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, useLocation } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionContext } from '../../../shared/auth/AuthSessionContext';
import { TasksPage } from './TasksPage';

const fetchMock = vi.fn<typeof fetch>();
const restoredId = '11111111-1111-4111-8111-111111111111';
const selectedId = '22222222-2222-4222-8222-222222222222';

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

function LocationProbe() {
    const location = useLocation();
    return <output data-testid="location">{location.pathname}{location.search}</output>;
}

function renderTasks(initialEntry: string) {
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });
    return render(
        <QueryClientProvider client={queryClient}>
            <AuthSessionContext.Provider value={{
                accessToken: 'session-token',
                isAuthenticated: true,
                role: null,
                setAccessToken: vi.fn(),
                logout: vi.fn(),
            }}>
                <MemoryRouter initialEntries={[initialEntry]}>
                    <LocationProbe />
                    <TasksPage />
                </MemoryRouter>
            </AuthSessionContext.Provider>
        </QueryClientProvider>,
    );
}

describe('TasksPage assignee filter', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        fetchMock.mockImplementation(async input => {
            const url = String(input);
            if (url.startsWith('/api/v1/tasks?')) {
                const page = Number(new URL(url, 'http://localhost').searchParams.get('page'));
                return createResponse(200, { items: [], page, pageSize: 50, totalCount: 0 });
            }
            if (url === '/api/v1/projects') {
                return createResponse(200, []);
            }
            return createResponse(404, {});
        });
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('shows Pendiente for ToDo in the filter and grid while preserving other status labels', async () => {
        const statuses = [
            ['ToDo', 'Pendiente'],
            ['InProgress', 'En curso'],
            ['InReview', 'En revisión'],
            ['Done', 'Completada'],
            ['Blocked', 'Bloqueada'],
        ] as const;
        fetchMock.mockImplementation(async input => {
            const url = String(input);
            if (url.startsWith('/api/v1/tasks?')) {
                const items = statuses.map(([status], index) => ({
                    id: `00000000-0000-4000-8000-${String(index + 1).padStart(12, '0')}`,
                    title: `Task ${index + 1}`,
                    status,
                    estimatedHours: 1,
                    dueDate: null,
                    createdAt: '2026-11-14T12:00:00Z',
                }));
                return createResponse(200, { items, page: 1, pageSize: 50, totalCount: items.length });
            }
            if (url === '/api/v1/projects') return createResponse(200, []);
            return createResponse(404, {});
        });
        renderTasks('/tasks');

        const grid = await screen.findByRole('region', { name: 'Lista de tareas' });
        const statusFilter = screen.getByRole('combobox', { name: 'Estado' });
        for (const [status, label] of statuses) {
            expect(within(grid).getByText(label)).toBeInTheDocument();
            expect(within(statusFilter).getByRole('option', { name: label })).toHaveValue(status);
        }
    });

    it('restores an unavailable ID and clears only assigneeId while retaining other task filters', async () => {
        renderTasks(`/tasks?assigneeId=${restoredId}&status=InProgress&projectId=${selectedId}&page=3&pageSize=50&sortBy=title&sortDirection=desc`);

        expect(await screen.findByText('Persona no disponible')).toBeInTheDocument();
        await waitFor(() => {
            expect(fetchMock.mock.calls.some(([input]) =>
                String(input).startsWith(`/api/v1/tasks?status=InProgress&assigneeId=${restoredId}`))).toBe(true);
        });

        await userEvent.click(screen.getByRole('button', { name: 'Limpiar persona asignada' }));
        await userEvent.click(screen.getByRole('button', { name: 'Aplicar filtros' }));

        await waitFor(() => {
            const params = new URLSearchParams(screen.getByTestId('location').textContent?.split('?')[1]);
            expect(params.has('assigneeId')).toBe(false);
            expect(params.get('status')).toBe('InProgress');
            expect(params.get('projectId')).toBe(selectedId);
            expect(params.get('sortBy')).toBe('title');
            expect(params.get('sortDirection')).toBe('desc');
            expect(params.get('page')).toBe('1');
        });
    });

    it('applies the selected directory ID and keeps directory paging out of task URL state', async () => {
        fetchMock.mockImplementation(async input => {
            const url = String(input);
            if (url.startsWith('/api/v1/tasks?')) {
                const page = Number(new URL(url, 'http://localhost').searchParams.get('page'));
                return createResponse(200, { items: [], page, pageSize: 50, totalCount: 0 });
            }
            if (url === '/api/v1/projects') return createResponse(200, []);
            if (url.startsWith('/api/v1/users/directory?')) {
                const page = Number(new URL(url, 'http://localhost').searchParams.get('page'));
                return createResponse(200, {
                    items: [{ id: selectedId, fullName: 'Grace Hopper' }],
                    page,
                    pageSize: 20,
                    totalCount: 21,
                });
            }
            return createResponse(200, { id: selectedId, fullName: 'Grace Hopper' });
        });
        renderTasks('/tasks?status=Done&page=3&sortBy=dueDate&sortDirection=asc');

        const search = screen.getByRole('combobox', { name: 'Persona asignada' });
        await userEvent.type(search, 'Grace');
        await screen.findByRole('option', { name: 'Grace Hopper' });
        await userEvent.click(screen.getByRole('button', { name: 'Página siguiente de personas' }));
        await waitFor(() => expect(fetchMock.mock.calls.some(([input]) =>
            String(input).includes('/api/v1/users/directory?search=Grace&page=2'))).toBe(true));

        const locationParams = new URLSearchParams(screen.getByTestId('location').textContent?.split('?')[1]);
        expect(locationParams.get('page')).toBe('3');
        expect(locationParams.get('status')).toBe('Done');
        expect(locationParams.has('assigneeId')).toBe(false);
        expect(search).toHaveValue('Grace');

        await userEvent.click(screen.getByRole('option', { name: 'Grace Hopper' }));
        await userEvent.click(screen.getByRole('button', { name: 'Aplicar filtros' }));

        await waitFor(() => {
            const params = new URLSearchParams(screen.getByTestId('location').textContent?.split('?')[1]);
            expect(params.get('assigneeId')).toBe(selectedId);
            expect(params.get('status')).toBe('Done');
            expect(params.get('sortBy')).toBe('dueDate');
            expect(params.get('sortDirection')).toBe('asc');
            expect(params.get('page')).toBe('1');
        });
        expect(fetchMock.mock.calls.some(([input]) =>
            String(input).startsWith(`/api/v1/tasks?status=Done&assigneeId=${selectedId}`))).toBe(true);
    });
});