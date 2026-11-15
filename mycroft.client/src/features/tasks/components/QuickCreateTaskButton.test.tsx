import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionContext } from '../../../shared/auth/AuthSessionContext';
import { QuickCreateTaskButton } from './QuickCreateTaskButton';

const fetchMock = vi.fn<typeof fetch>();
const projectId = '11111111-1111-4111-8111-111111111111';

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

function renderQuickCreateTaskButton() {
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
                <QuickCreateTaskButton />
            </AuthSessionContext.Provider>
        </QueryClientProvider>,
    );
}

describe('QuickCreateTaskButton', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('creates a task with only the approved request fields', async () => {
        fetchMock.mockImplementation(async (input, init) => {
            if (String(input) === '/api/v1/projects') {
                return createResponse(200, [{ id: projectId, name: 'Proyecto Alfa' }]);
            }
            if (String(input) === '/api/v1/tasks' && init?.method === 'POST') {
                return createResponse(201, { id: '22222222-2222-4222-8222-222222222222' });
            }
            return createResponse(404, {});
        });
        const user = userEvent.setup();
        renderQuickCreateTaskButton();

        await user.click(screen.getByRole('button', { name: 'Nueva tarea' }));
        await user.type(await screen.findByLabelText('Título'), 'Preparar informe');
        await user.type(screen.getByLabelText('Descripción'), 'Resumen del proyecto');
        await user.type(screen.getByLabelText('Horas estimadas'), '3');
        await user.selectOptions(await screen.findByLabelText('Proyecto'), projectId);
        await user.selectOptions(screen.getByLabelText('Estado'), 'ToDo');
        await user.click(screen.getByRole('button', { name: 'Crear tarea' }));

        expect(await screen.findByRole('status')).toHaveTextContent('Tarea creada');
        await waitFor(() => {
            const createCall = fetchMock.mock.calls.find(([input]) => String(input) === '/api/v1/tasks');
            expect(createCall?.[1]?.body).toBe(JSON.stringify({
                title: 'Preparar informe',
                description: 'Resumen del proyecto',
                estimatedHours: 3,
                projectId,
                status: 'ToDo',
                reason: null,
                dueDate: null,
            }));
        });
        expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
    });

    it('disables submission for fractional estimated hours without sending a request', async () => {
        fetchMock.mockResolvedValue(createResponse(200, [{ id: projectId, name: 'Proyecto Alfa' }]));
        const user = userEvent.setup();
        renderQuickCreateTaskButton();

        await user.click(screen.getByRole('button', { name: 'Nueva tarea' }));
        await user.type(await screen.findByLabelText('Título'), 'Preparar informe');
        await user.type(screen.getByLabelText('Descripción'), 'Resumen del proyecto');
        await user.type(screen.getByLabelText('Horas estimadas'), '1.5');
        await user.selectOptions(await screen.findByLabelText('Proyecto'), projectId);
        expect(screen.getByRole('button', { name: 'Crear tarea' })).toBeDisabled();

        expect(fetchMock.mock.calls.some(([input]) => String(input) === '/api/v1/tasks')).toBe(false);
    });

    it.each([
        [400, { errors: { Title: ['El título no es válido.'] } }, 'El título no es válido.'],
        [401, {}, 'Tu sesión ya no está disponible. Inicia sesión e inténtalo de nuevo.'],
        [404, {}, 'El proyecto seleccionado ya no está disponible. Elige otro proyecto.'],
    ])('preserves entered values when the API returns %i', async (status, body, message) => {
        fetchMock.mockImplementation(async (input, init) => {
            if (String(input) === '/api/v1/projects') {
                return createResponse(200, [{ id: projectId, name: 'Proyecto Alfa' }]);
            }
            if (String(input) === '/api/v1/tasks' && init?.method === 'POST') {
                return createResponse(status, body);
            }
            return createResponse(404, {});
        });
        const user = userEvent.setup();
        renderQuickCreateTaskButton();

        await user.click(screen.getByRole('button', { name: 'Nueva tarea' }));
        const titleInput = await screen.findByLabelText('Título');
        await user.type(titleInput, 'Preparar informe');
        await user.type(screen.getByLabelText('Descripción'), 'Resumen del proyecto');
        await user.type(screen.getByLabelText('Horas estimadas'), '3');
        await user.selectOptions(await screen.findByLabelText('Proyecto'), projectId);
        await user.selectOptions(screen.getByLabelText('Estado'), 'ToDo');
        await user.click(screen.getByRole('button', { name: 'Crear tarea' }));

        expect(await screen.findByText(message)).toBeInTheDocument();
        expect(screen.getByRole('dialog')).toBeInTheDocument();
        expect(titleInput).toHaveValue('Preparar informe');
        expect(screen.getByLabelText('Descripción')).toHaveValue('Resumen del proyecto');
        expect(screen.getByLabelText('Horas estimadas')).toHaveValue(3);
    });

    it('disables submission when the organization has no projects', async () => {
        fetchMock.mockResolvedValue(createResponse(200, []));
        const user = userEvent.setup();
        renderQuickCreateTaskButton();

        await user.click(screen.getByRole('button', { name: 'Nueva tarea' }));

        expect(await screen.findByText('No hay proyectos disponibles.')).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Crear tarea' })).toBeDisabled();
        expect(fetchMock.mock.calls.some(([input]) => String(input) === '/api/v1/tasks')).toBe(false);
    });
});