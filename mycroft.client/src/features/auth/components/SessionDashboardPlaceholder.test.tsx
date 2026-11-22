import { useEffect } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import App from '../../../App';

function AuthenticatedApp() {
    const { setAccessToken } = useAuthSession();

    useEffect(() => {
        setAccessToken('session-token');
    }, [setAccessToken]);

    return <App />;
}

function SessionProbe() {
    const { isAuthenticated } = useAuthSession();

    return <output aria-label="Sesión activa">{isAuthenticated ? 'sí' : 'no'}</output>;
}

function renderApp(path: string, authenticated = false, historyState: unknown = {}) {
    window.history.replaceState(historyState, '', path);
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });

    return render(
        <QueryClientProvider client={queryClient}>
            <AuthSessionProvider>
                <SessionProbe />
                {authenticated ? <AuthenticatedApp /> : <App />}
            </AuthSessionProvider>
        </QueryClientProvider>,
    );
}

describe('PrivateAppLayout', () => {
    beforeEach(() => {
        vi.spyOn(globalThis, 'fetch').mockImplementation(async (input) => {
            const path = String(input);
            const body = path.endsWith('/stats')
                ? { pendingTasksCount: 3, blockedTasksCount: 1 }
                : path.endsWith('/time-entries/context')
                    ? { timeZoneId: 'UTC', serverNowUtc: '2026-11-22T12:00:00Z' }
                    : path.endsWith('/time-entries/eligible-tasks')
                        ? [{
                            id: '11111111-1111-4111-8111-111111111111',
                            title: 'Preparar informe',
                            status: 'InProgress',
                        }]
                        : path.includes('/time-entries/daily?')
                            ? {
                                localDate: '2026-11-22',
                                totalMinutes: 0,
                                isJustified: false,
                                absence: null,
                                entries: [],
                            }
                            : path.includes('/time-entries/monthly?')
                                ? [{ localDate: '2026-11-22', totalMinutes: 0, isJustified: false }]
                            : [
                    {
                        actorUserId: '00000000-0000-4000-8000-000000000001',
                        actorName: 'Ana Ruiz',
                        action: 'TaskStatusChanged',
                        taskId: '00000000-0000-4000-8000-000000000002',
                        taskTitle: 'Preparar informe trimestral',
                        createdAt: '2026-11-07T16:30:00Z',
                        previousStatus: 'InProgress',
                        newStatus: 'Done',
                    },
                    {
                        actorUserId: '00000000-0000-4000-8000-000000000003',
                        actorName: 'Luis Soto',
                        action: 'TaskSoftDeleted',
                        taskId: '00000000-0000-4000-8000-000000000004',
                        taskTitle: 'Tarea archivada',
                        createdAt: '2026-11-07T15:10:00Z',
                        previousStatus: null,
                        newStatus: null,
                    },
                            ];

            return {
                ok: true,
                status: 200,
                json: async () => body,
            } as Response;
        });
    });

    afterEach(() => {
        vi.restoreAllMocks();
        window.history.replaceState({}, '', '/');
    });

    it('redirects a new in-memory session to login when dashboard is opened after reload', async () => {
        renderApp('/dashboard');

        expect(await screen.findByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'Home' })).not.toBeInTheDocument();
        expect(window.location.pathname).toBe('/login');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
    });

    it('renders Home in the private shell and logs out through the accessible user menu', async () => {
        const user = userEvent.setup();
        renderApp('/dashboard', true);

        expect(await screen.findByRole('heading', { name: 'Home' })).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Home' })).toHaveAttribute('aria-current', 'page');
        expect(await screen.findByLabelText('3 tareas pendientes')).toBeInTheDocument();
        expect(screen.getByLabelText('1 tareas bloqueadas')).toBeInTheDocument();
        expect(await screen.findByText('Ana Ruiz')).toBeInTheDocument();
        expect(screen.getByText((_, element) => element?.classList.contains('dashboard-activity__transition') ?? false))
            .toHaveTextContent('En curso → Completada');
        expect(screen.getByRole('link', { name: 'Preparar informe trimestral' })).toHaveAttribute(
            'href',
            '/tasks/00000000-0000-4000-8000-000000000002/history',
        );
        const deletedTask = screen.getByText('Tarea archivada');
        expect(deletedTask.closest('li')?.querySelector('a')).toBeNull();
        expect(screen.queryByText('session-token')).not.toBeInTheDocument();

        await user.click(screen.getByRole('button', { name: 'Menú de usuario' }));
        expect(screen.getByRole('menuitem', { name: 'Perfil' })).toHaveAttribute('href', '/profile');
        await user.click(screen.getByRole('menuitem', { name: 'Cerrar sesión' }));

        expect(await screen.findByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
        expect(window.location.pathname).toBe('/login');
    });

    it('supports keyboard navigation and Escape in the user menu', async () => {
        const user = userEvent.setup();
        renderApp('/dashboard', true);

        const trigger = screen.getByRole('button', { name: 'Menú de usuario' });
        await user.click(trigger);
        const profileItem = screen.getByRole('menuitem', { name: 'Perfil' });
        expect(profileItem).toHaveFocus();

        await user.keyboard('{ArrowDown}');
        expect(screen.getByRole('menuitem', { name: 'Cerrar sesión' })).toHaveFocus();
        await user.keyboard('{Escape}');

        expect(trigger).toHaveFocus();
        expect(screen.queryByRole('menu')).not.toBeInTheDocument();
    });

    it('keeps the authenticated shell on the functional calendar route', async () => {
        const user = userEvent.setup();
        renderApp('/dashboard', true);

        await user.click(screen.getByRole('link', { name: 'Calendario' }));

        expect(await screen.findByRole('heading', { name: 'Calendario' })).toBeInTheDocument();
        expect(screen.getByRole('region', { name: 'Tareas por fecha de vencimiento' })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Nueva tarea' })).toBeInTheDocument();
        expect(screen.queryByText('Próximamente')).not.toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Calendario' })).toHaveAttribute('aria-current', 'page');
        expect(screen.getByRole('navigation', { name: 'Navegación principal' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/calendar');
    });

    it('shows the monthly grid and separate forms in the authenticated shell', async () => {
        const user = userEvent.setup();
        renderApp('/dashboard', true);

        await user.click(screen.getByRole('link', { name: 'Control horario' }));

        expect(await screen.findByRole('heading', { name: 'Control horario' })).toBeInTheDocument();
        expect(await screen.findByRole('heading', { name: /noviembre de 2026/i })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /2026-11-22, 0 h 00 min/ })).toBeInTheDocument();
        expect(screen.queryByRole('dialog')).not.toBeInTheDocument();

        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));
        expect(screen.getByRole('dialog', { name: 'Nueva imputación' })).toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'Registrar tiempo' })).toBeInTheDocument();
        await user.keyboard('{Escape}');

        await user.click(screen.getByRole('button', { name: 'Nueva ausencia' }));
        expect(screen.getByRole('dialog', { name: 'Nueva ausencia' })).toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'Registrar ausencia' })).toBeInTheDocument();
        expect(screen.queryByText('Próximamente')).not.toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Control horario' })).toHaveAttribute('aria-current', 'page');
        expect(screen.getByRole('navigation', { name: 'Navegación principal' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/time-tracking');
    });

    it('opens the profile route from the user menu', async () => {
        const user = userEvent.setup();
        renderApp('/dashboard', true);

        await user.click(screen.getByRole('button', { name: 'Menú de usuario' }));
        await user.click(screen.getByRole('menuitem', { name: 'Perfil' }));

        expect(await screen.findByRole('heading', { name: 'Perfil' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/profile');
    });

    it('announces the registration toast once, consumes navigation state and allows dismissal', async () => {
        const user = userEvent.setup();
        window.history.replaceState(
            { usr: { toastMessage: 'Registro completado' }, key: 'registration-toast', idx: 0 },
            '',
            '/dashboard',
        );
        renderApp('/dashboard', true, window.history.state);

        expect(await screen.findByText('Registro completado')).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Cerrar notificación' })).toBeInTheDocument();
        expect(window.history.state.usr).toBeNull();

        await user.click(screen.getByRole('button', { name: 'Cerrar notificación' }));

        expect(screen.queryByText('Registro completado')).not.toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'Home' })).toBeInTheDocument();
    });

    it.each(['/login', '/'])('redirects an active session from %s to dashboard', async (path) => {
        renderApp(path, true);

        expect(await screen.findByRole('heading', { name: 'Home' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/dashboard');
    });
});