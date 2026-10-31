import { act, fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider, useAuthSession } from '../../../shared/auth/AuthSessionProvider';
import App from '../../../App';
import { identityApi, IdentityApiError } from '../services/identityApi';
import { REGISTRATION_ERROR_MESSAGE, RegistrationApiError, registrationApi } from '../services/registrationApi';

function SessionProbe() {
    const { isAuthenticated } = useAuthSession();

    return <output aria-label="Sesión activa">{isAuthenticated ? 'sí' : 'no'}</output>;
}

function renderApp(path = '/register') {
    window.history.replaceState({}, '', path);

    return render(
        <AuthSessionProvider>
            <SessionProbe />
            <App />
        </AuthSessionProvider>,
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
            new RegistrationApiError(409, REGISTRATION_ERROR_MESSAGE),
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

    it('navigates to dashboard only after registration and login succeed', async () => {
        const user = userEvent.setup();
        let resolveRegistration: () => void = () => undefined;
        const register = vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
        }));
        const login = vi.spyOn(identityApi, 'login').mockResolvedValue({ accessToken: 'session-token' });
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.type(screen.getByLabelText('Confirmar contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(screen.getByRole('button', { name: /Procesando/ })).toBeDisabled();
        expect(register).toHaveBeenCalledWith({
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
            password: 'Strong!Pass1',
        });

        await act(async () => {
            resolveRegistration();
        });

        expect(login).toHaveBeenCalledWith({ email: 'ada@example.com', password: 'Strong!Pass1' });
        expect(await screen.findByRole('heading', { name: 'Acceso confirmado' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/dashboard');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('sí');
    });

    it('remains on registration with a generic error and no session when login fails', async () => {
        const user = userEvent.setup();
        vi.spyOn(registrationApi, 'register').mockResolvedValue();
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.type(screen.getByLabelText('Confirmar contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Usuario no autorizado');
        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
        expect(window.location.pathname).toBe('/register');
    });

    it('opens the registration form from the public home CTA', async () => {
        const user = userEvent.setup();
        renderApp('/');

        await user.click(screen.getByRole('link', { name: /Explorar registro/ }));

        expect(await screen.findByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/register');
    });
});