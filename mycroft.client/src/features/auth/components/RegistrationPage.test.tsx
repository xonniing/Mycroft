import { act, fireEvent, render, screen, waitFor } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import App from '../../../App';
import { identityApi } from '../services/identityApi';
import { REGISTRATION_ERROR_MESSAGE, RegistrationApiError, registrationApi } from '../services/registrationApi';

function SessionProbe() {
    const { isAuthenticated } = useAuthSession();

    return <output aria-label="Sesión activa">{isAuthenticated ? 'sí' : 'no'}</output>;
}

function renderApp(path = '/register') {
    window.history.replaceState({}, '', path);
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });

    return render(
        <QueryClientProvider client={queryClient}>
            <AuthSessionProvider>
                <SessionProbe />
                <App />
            </AuthSessionProvider>
        </QueryClientProvider>,
    );
}

describe('RegistrationPage', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
        window.history.replaceState({}, '', '/register');
    });

    afterEach(() => {
        window.history.replaceState({}, '', '/');
    });

    it('shows the four registration fields, password policy and login link on the public route', () => {
        renderApp();

        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(screen.getByRole('textbox', { name: 'Nombre completo' })).toHaveAttribute('maxLength', '88');
        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toHaveAttribute('type', 'email');
        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toHaveAttribute('maxLength', '150');
        expect(screen.getByLabelText('Contraseña')).toHaveAttribute('type', 'password');
        expect(screen.getByLabelText('Confirmar contraseña')).toHaveAttribute('type', 'password');
        expect(screen.getByText(/mínimo 8 caracteres.*mayúscula.*minúscula.*dígito.*símbolo/i)).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toHaveAttribute('href', '/login');
        expect(screen.getByRole('link', { name: 'Mycroft, inicio' })).toHaveAttribute('href', '/');
        expect(document.querySelector('.auth-brand-mark')).toHaveTextContent('M');
        expect(screen.queryByRole('button', { name: /google|chatgpt|apple|microsoft|passkey|sso/i })).not.toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'Una estructura para avanzar.' })).not.toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'La confianza empieza con la identidad.' })).not.toBeInTheDocument();
        expect(document.querySelectorAll('.registration-form-wrap input')).toHaveLength(4);
    });

    it('toggles registration and confirmation visibility independently', async () => {
        const user = userEvent.setup();
        renderApp();

        const password = screen.getByLabelText('Contraseña');
        const confirmation = screen.getByLabelText('Confirmar contraseña');
        expect(password).toHaveAttribute('type', 'password');
        expect(confirmation).toHaveAttribute('type', 'password');

        await user.click(screen.getByRole('button', { name: 'Mostrar contraseña de registro' }));

        expect(password).toHaveAttribute('type', 'text');
        expect(confirmation).toHaveAttribute('type', 'password');

        await user.click(screen.getByRole('button', { name: 'Mostrar confirmación de contraseña' }));

        expect(password).toHaveAttribute('type', 'text');
        expect(confirmation).toHaveAttribute('type', 'text');

        await user.click(screen.getByRole('button', { name: 'Ocultar contraseña de registro' }));

        expect(password).toHaveAttribute('type', 'password');
        expect(confirmation).toHaveAttribute('type', 'text');
    });

    it('validates password confirmation live and blocks submission until values match', async () => {
        const user = userEvent.setup();
        const register = vi.spyOn(registrationApi, 'register');
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        const confirmation = screen.getByLabelText('Confirmar contraseña');
        await user.type(confirmation, 'Strong!Pass2');

        expect(screen.getByRole('alert')).toHaveTextContent('Las contraseñas no coinciden');
        expect(confirmation).toHaveAttribute('aria-invalid', 'true');
        expect(screen.getByRole('button', { name: /Crear cuenta/ })).toBeDisabled();
        fireEvent.submit(confirmation.closest('form')!);
        expect(register).not.toHaveBeenCalled();

        await user.clear(confirmation);
        await user.type(confirmation, 'Strong!Pass1');

        expect(screen.queryByRole('alert')).not.toBeInTheDocument();
        expect(confirmation).toHaveAttribute('aria-invalid', 'false');
        expect(screen.getByRole('button', { name: /Crear cuenta/ })).toBeEnabled();
    });

    it('does not submit a password that fails the visible policy', async () => {
        const user = userEvent.setup();
        const register = vi.spyOn(registrationApi, 'register');
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        const password = screen.getByLabelText('Contraseña');
        await user.type(password, 'weakpass');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(password).toBeInvalid();
        expect(register).not.toHaveBeenCalled();
    });

    it('shows a generic rejection without navigating or exposing server details', async () => {
        const user = userEvent.setup();
        vi.spyOn(registrationApi, 'register').mockRejectedValue(
            new RegistrationApiError(400, REGISTRATION_ERROR_MESSAGE),
        );
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.type(screen.getByLabelText('Confirmar contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(await screen.findByRole('alert')).toHaveTextContent(REGISTRATION_ERROR_MESSAGE);
        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/register');
    });

    it('keeps one blocking load through registration and auto-login, then navigates to dashboard', async () => {
        const user = userEvent.setup();
        let resolveRegistration: (result: 'created' | 'emailAlreadyRegistered') => void = () => undefined;
        const register = vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
        }));
        let resolveLogin: (response: { accessToken: string }) => void = () => undefined;
        const login = vi.spyOn(identityApi, 'login').mockReturnValue(new Promise((resolve) => {
            resolveLogin = resolve;
        }));
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.type(screen.getByLabelText('Confirmar contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(register).toHaveBeenCalledTimes(1);
        expect(register).toHaveBeenCalledWith({
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
            password: 'Strong!Pass1',
        });
        expect(document.querySelector('.blocking-loading-overlay__content')).toHaveTextContent('Creando cuenta…');
        expect(document.querySelector('.auth-layout')).toHaveAttribute('inert');
        expect(window.location.pathname).toBe('/register');

        fireEvent.submit(document.querySelector<HTMLFormElement>('.auth-form')!);
        expect(register).toHaveBeenCalledTimes(1);

        await act(async () => {
            resolveRegistration('created');
            await Promise.resolve();
        });

        await waitFor(() => expect(login).toHaveBeenCalledTimes(1));
        expect(login).toHaveBeenCalledWith({ email: 'ada@example.com', password: 'Strong!Pass1' });
        expect(document.querySelector('.blocking-loading-overlay__content')).toHaveTextContent('Iniciando sesión…');
        expect(document.querySelector('.auth-layout')).toHaveAttribute('inert');
        expect(window.location.pathname).toBe('/register');

        await act(async () => {
            resolveLogin({ accessToken: 'session-token' });
        });

        expect(await screen.findByRole('heading', { name: 'Home' })).toBeInTheDocument();
        expect(await screen.findByText('Registro completado')).toBeInTheDocument();
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('sí');
        expect(window.location.pathname).toBe('/dashboard');
        expect(screen.queryByText('session-token')).not.toBeInTheDocument();
    });

    it('keeps the public home open when its registration CTA targets a new tab', () => {
        renderApp('/');

        const registrationLink = screen.getByRole('link', { name: /Explorar registro/ });
        expect(registrationLink).toHaveAttribute('target', '_blank');
        expect(registrationLink).toHaveAttribute('rel', 'noopener noreferrer');
        expect(window.location.pathname).toBe('/');
    });

    it('shows an explicit active-email message and stays on registration without authenticating', async () => {
        const user = userEvent.setup();
        vi.spyOn(registrationApi, 'register').mockResolvedValue('emailAlreadyRegistered');
        const login = vi.spyOn(identityApi, 'login');
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.type(screen.getByLabelText('Confirmar contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Este correo ya está registrado.');
        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/register');
        expect(login).not.toHaveBeenCalled();
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
    });

    it('offers login and prevents resubmission when automatic login fails after account creation', async () => {
        const user = userEvent.setup();
        const register = vi.spyOn(registrationApi, 'register').mockResolvedValue('created');
        vi.spyOn(identityApi, 'login').mockRejectedValue(new Error('Unavailable'));
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.type(screen.getByLabelText('Confirmar contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(await screen.findByRole('alert')).toHaveTextContent('La cuenta se creó, pero no se pudo iniciar sesión.');
        expect(screen.getByRole('link', { name: 'Ir a iniciar sesión' })).toHaveAttribute('href', '/login');
        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /Crear cuenta/ })).toBeDisabled();
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
        expect(window.location.pathname).toBe('/register');

        fireEvent.submit(screen.getByRole('button', { name: /Crear cuenta/ }).closest('form')!);

        expect(register).toHaveBeenCalledTimes(1);
    });
});