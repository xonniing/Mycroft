import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import App from '../../../App';
import { IdentityApiError, identityApi } from '../../auth/services/identityApi';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';

function renderApp() {
    return render(
        <AuthSessionProvider>
            <App />
        </AuthSessionProvider>,
    );
}

describe('PublicHomePage', () => {
    beforeEach(() => {
        window.history.pushState({}, '', '/');
    });

    it('presents Mycroft, capabilities, security, and both public actions', () => {
        renderApp();

        expect(screen.getByRole('heading', { name: 'Mycroft', level: 1 })).toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'Una estructura para avanzar.' })).toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'La confianza empieza con la identidad.' })).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Crear cuenta' })).toHaveAttribute('href', '/register');
        expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toHaveAttribute('href', '/login');
        expect(document.querySelectorAll('.public-brand-mark')).toHaveLength(2);
        expect([...document.querySelectorAll('.public-brand-mark')].map((mark) => mark.textContent)).toEqual(['M', 'M']);
        expect(screen.queryByText('UN MISMO HILO DE TRABAJO')).not.toBeInTheDocument();
        expect(screen.queryByText('IDENTIDAD / SEGURIDAD')).not.toBeInTheDocument();
        expect(screen.queryByText('Acceder a Mycroft')).not.toBeInTheDocument();
        expect(screen.queryByText(/verificación adicional por código/i)).not.toBeInTheDocument();
        expect(screen.getByText(`© ${new Date().getFullYear()} Mycroft`)).toBeInTheDocument();
    });

    it('routes visitors to the registration form', async () => {
        const user = userEvent.setup();
        renderApp();

        await user.click(screen.getByRole('link', { name: 'Crear cuenta' }));

        expect(screen.getByRole('heading', { name: 'Crear cuenta' })).toBeInTheDocument();
        expect(screen.getByRole('textbox', { name: 'Nombre completo' })).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toHaveAttribute('href', '/login');
    });

    it('routes visitors to the existing authentication page', async () => {
        const user = userEvent.setup();
        renderApp();

        await user.click(screen.getByRole('link', { name: 'Iniciar sesión' }));

        expect(screen.getByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
    });

    it('shows an unavailable message when the login service cannot be reached', async () => {
        const user = userEvent.setup();
        vi.spyOn(identityApi, 'login').mockRejectedValue(
            new IdentityApiError(0, 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.'),
        );
        renderApp();

        await user.click(screen.getByRole('link', { name: 'Iniciar sesión' }));
        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(screen.getByRole('alert')).toHaveTextContent('No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
        expect(screen.getByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
    });
});