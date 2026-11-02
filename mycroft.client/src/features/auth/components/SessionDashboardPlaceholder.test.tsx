import { useEffect } from 'react';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it } from 'vitest';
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

    return render(
        <AuthSessionProvider>
            <SessionProbe />
            {authenticated ? <AuthenticatedApp /> : <App />}
        </AuthSessionProvider>,
    );
}

describe('SessionDashboardPlaceholder', () => {
    afterEach(() => {
        window.history.replaceState({}, '', '/');
    });

    it('redirects a new in-memory session to login when dashboard is opened after reload', async () => {
        renderApp('/dashboard');

        expect(await screen.findByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'Acceso confirmado' })).not.toBeInTheDocument();
        expect(window.location.pathname).toBe('/login');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
    });

    it('shows only the provisional session state and logs out accessibly', async () => {
        const user = userEvent.setup();
        renderApp('/dashboard', true);

        expect(await screen.findByRole('heading', { name: 'Acceso confirmado' })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Cerrar sesión' })).toBeInTheDocument();
        expect(screen.queryByText('session-token')).not.toBeInTheDocument();

        await user.click(screen.getByRole('button', { name: 'Cerrar sesión' }));

        expect(await screen.findByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
        expect(window.location.pathname).toBe('/login');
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
        expect(screen.getByRole('heading', { name: 'Acceso confirmado' })).toBeInTheDocument();
    });

    it.each(['/login', '/'])('redirects an active session from %s to dashboard', async (path) => {
        renderApp(path, true);

        expect(await screen.findByRole('heading', { name: 'Acceso confirmado' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/dashboard');
    });
});