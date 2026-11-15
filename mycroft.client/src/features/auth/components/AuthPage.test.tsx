import { useEffect } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { act, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { BrowserRouter, Navigate, Route, Routes, useLocation } from 'react-router-dom';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import type { AuthenticationResponse } from '../types/auth';
import { IdentityApiError, identityApi } from '../services/identityApi';
import { AuthPage } from './AuthPage';
import App from '../../../App';

function LocationProbe() {
    const { pathname } = useLocation();

    return <output aria-label="Ruta actual">{pathname}</output>;
}

function SessionProbe() {
    const { isAuthenticated } = useAuthSession();

    return <output aria-label="Sesión activa">{isAuthenticated ? 'sí' : 'no'}</output>;
}

function AuthenticatedApp() {
    const { setAccessToken } = useAuthSession();

    useEffect(() => {
        setAccessToken('session-token');
    }, [setAccessToken]);

    return <App />;
}

function renderAuthPage() {
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });

    return render(
        <QueryClientProvider client={queryClient}>
            <AuthSessionProvider>
                <BrowserRouter>
                    <LocationProbe />
                    <SessionProbe />
                    <Routes>
                        <Route path="/login" element={<AuthPage />} />
                        <Route path="/dashboard" element={<main>Dashboard de prueba</main>} />
                        <Route path="*" element={<Navigate to="/login" replace />} />
                    </Routes>
                </BrowserRouter>
            </AuthSessionProvider>
        </QueryClientProvider>,
    );
}

describe('AuthPage', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
        window.history.replaceState({}, '', '/login');
    });

    afterEach(() => {
        window.history.replaceState({}, '', '/');
    });

    it('shows only email and password and links to registration', () => {
        renderAuthPage();

        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toBeInTheDocument();
        expect(screen.getByLabelText('Contraseña')).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Crear cuenta' })).toHaveAttribute('href', '/register');
        expect(screen.getByRole('link', { name: 'Mycroft, inicio' })).toHaveAttribute('href', '/');
        expect(document.querySelector('.auth-brand-mark')).toHaveTextContent('M');
        expect(screen.queryByRole('button', { name: /google|chatgpt|apple|microsoft|passkey|sso/i })).not.toBeInTheDocument();
        expect(screen.queryByLabelText(/código de verificación/i)).not.toBeInTheDocument();
        expect(screen.queryByText(/recuperar contraseña|mfa|verificación/i)).not.toBeInTheDocument();
    });

    it('toggles the login password visibility independently', async () => {
        const user = userEvent.setup();
        renderAuthPage();

        const password = screen.getByLabelText('Contraseña');
        expect(password).toHaveAttribute('type', 'password');

        await user.click(screen.getByRole('button', { name: 'Mostrar contraseña de acceso' }));

        expect(password).toHaveAttribute('type', 'text');
        expect(screen.getByRole('button', { name: 'Ocultar contraseña de acceso' })).toHaveAttribute('aria-pressed', 'true');

        await user.click(screen.getByRole('button', { name: 'Ocultar contraseña de acceso' }));

        expect(password).toHaveAttribute('type', 'password');
    });

    it('renders the login route without the public home sections', () => {
        window.history.replaceState({}, '', '/login');
        render(
            <AuthSessionProvider>
                <App />
            </AuthSessionProvider>,
        );

        expect(screen.getByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'Una estructura para avanzar.' })).not.toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'La confianza empieza con la identidad.' })).not.toBeInTheDocument();
    });

    it('shows a generic authorization message when credentials are rejected', async () => {
        const user = userEvent.setup();
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        renderAuthPage();

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'wrong');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(screen.getByRole('alert')).toHaveTextContent('Usuario no autorizado');
        expect(screen.getByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(screen.getByLabelText('Ruta actual')).toHaveTextContent('/login');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
    });

    it('shows loading state, establishes the session and navigates without exposing the token', async () => {
        const user = userEvent.setup();
        let resolveLogin: (response: AuthenticationResponse) => void = () => undefined;
        const login = vi.spyOn(identityApi, 'login').mockReturnValue(new Promise((resolve) => {
            resolveLogin = resolve;
        }));
        renderAuthPage();

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(document.querySelector<HTMLButtonElement>('.primary-button')).toBeDisabled();
        expect(document.querySelector('.blocking-loading-overlay__content')).toHaveTextContent('Iniciando sesión…');
        expect(document.querySelector('.auth-layout')).toHaveAttribute('inert');
        resolveLogin({ accessToken: 'session-token' });

        expect(await screen.findByText('Dashboard de prueba')).toBeInTheDocument();
        expect(document.querySelector('.blocking-loading-overlay')).not.toBeInTheDocument();
        expect(login).toHaveBeenCalledWith({ email: 'person@example.com', password: 'password' });
        expect(screen.getByLabelText('Ruta actual')).toHaveTextContent('/dashboard');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('sí');
        expect(screen.queryByText('session-token')).not.toBeInTheDocument();
    });

    it('keeps the form pending without a session while login retries are unresolved', async () => {
        const user = userEvent.setup();
        let resolveLogin: (response: AuthenticationResponse) => void = () => undefined;
        const login = vi.spyOn(identityApi, 'login').mockReturnValue(new Promise((resolve) => {
            resolveLogin = resolve;
        }));
        renderAuthPage();

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(login).toHaveBeenCalledTimes(1);
        expect(document.querySelector<HTMLButtonElement>('.primary-button')).toBeDisabled();
        expect(document.querySelector('.blocking-loading-overlay__content')).toHaveTextContent('Iniciando sesión…');
        expect(screen.getByLabelText('Ruta actual')).toHaveTextContent('/login');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');

        await act(async () => {
            resolveLogin({ accessToken: 'session-token' });
        });

        expect(await screen.findByText('Dashboard de prueba')).toBeInTheDocument();
        expect(screen.getByLabelText('Ruta actual')).toHaveTextContent('/dashboard');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('sí');
    });

    it('allows retry after an unavailable login request', async () => {
        const user = userEvent.setup();
        const login = vi.spyOn(identityApi, 'login')
            .mockRejectedValueOnce(new IdentityApiError(0, 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.'))
            .mockResolvedValueOnce({ accessToken: 'session-token' });
        renderAuthPage();

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(await screen.findByRole('alert')).toHaveTextContent('No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
        expect(screen.getByRole('button', { name: /Continuar/ })).toBeEnabled();
        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toHaveValue('person@example.com');
        expect(screen.getByLabelText('Contraseña')).toHaveValue('password');
        expect(screen.getByLabelText('Ruta actual')).toHaveTextContent('/login');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');

        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(await screen.findByText('Dashboard de prueba')).toBeInTheDocument();
        expect(login).toHaveBeenCalledTimes(2);
        expect(screen.getByLabelText('Ruta actual')).toHaveTextContent('/dashboard');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('sí');
    });

    it.each(['/login', '/'])('redirects an active session from %s to the dashboard', async (path) => {
        window.history.replaceState({}, '', path);
        const queryClient = new QueryClient({
            defaultOptions: { queries: { retry: false, gcTime: 0 } },
        });
        render(
            <QueryClientProvider client={queryClient}>
                <AuthSessionProvider>
                    <AuthenticatedApp />
                </AuthSessionProvider>
            </QueryClientProvider>,
        );

        expect(await screen.findByRole('heading', { name: 'Home' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/dashboard');
    });
});