import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider, useAuthSession } from '../../../shared/auth/AuthSessionProvider';
import App from '../../../App';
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

    it('shows the three registration fields, password policy and login link on the public route', () => {
        renderApp();

        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(screen.getByRole('textbox', { name: 'Nombre completo' })).toHaveAttribute('maxLength', '88');
        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toHaveAttribute('type', 'email');
        expect(screen.getByLabelText('Contraseña')).toHaveAttribute('type', 'password');
        expect(screen.getByText(/mínimo 8 caracteres.*mayúscula.*minúscula.*dígito.*símbolo/i)).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toHaveAttribute('href', '/login');
        expect(screen.getByRole('link', { name: 'Mycroft, inicio' })).toHaveAttribute('href', '/');
        expect(document.querySelector('.auth-brand-mark')).toHaveTextContent('M');
        expect(screen.queryByRole('button', { name: /google|chatgpt|apple|microsoft|passkey|sso/i })).not.toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'Una estructura para avanzar.' })).not.toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'La confianza empieza con la identidad.' })).not.toBeInTheDocument();
        expect(document.querySelectorAll('.registration-form-wrap input')).toHaveLength(3);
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
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(await screen.findByRole('alert')).toHaveTextContent(REGISTRATION_ERROR_MESSAGE);
        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/register');
    });

    it('shows loading, then navigates to login without creating a session', async () => {
        const user = userEvent.setup();
        let resolveRegistration: () => void = () => undefined;
        const register = vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
        }));
        renderApp();

        await user.type(screen.getByRole('textbox', { name: 'Nombre completo' }), 'Ada Lovelace');
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'ada@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'Strong!Pass1');
        await user.click(screen.getByRole('button', { name: /Crear cuenta/ }));

        expect(screen.getByRole('button', { name: /Creando cuenta/ })).toBeDisabled();
        expect(register).toHaveBeenCalledWith({
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
            password: 'Strong!Pass1',
        });

        resolveRegistration();

        expect(await screen.findByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/login');
        expect(screen.getByLabelText('Sesión activa')).toHaveTextContent('no');
    });

    it('opens the registration form from the public home CTA', async () => {
        const user = userEvent.setup();
        renderApp('/');

        await user.click(screen.getByRole('link', { name: /Explorar registro/ }));

        expect(await screen.findByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(window.location.pathname).toBe('/register');
    });
});