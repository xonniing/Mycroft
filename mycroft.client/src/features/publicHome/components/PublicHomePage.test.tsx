import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { MemoryRouter } from 'react-router-dom';
import App from '../../../App';
import { IdentityApiError, identityApi } from '../../auth/services/identityApi';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { PublicHomePage } from './PublicHomePage';

function renderApp(path = '/') {
    window.history.pushState({}, '', path);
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
        expect(screen.getByText('DEL PLAN A LO COTIDIANO')).toBeInTheDocument();
        const headerRegisterLink = screen.getByRole('link', { name: 'Crear cuenta' });
        expect(headerRegisterLink).toHaveAttribute('href', '/register');
        expect(headerRegisterLink).toHaveAttribute('target', '_blank');
        expect(headerRegisterLink).toHaveAttribute('rel', 'noopener noreferrer');
        const headerLoginLink = screen.getByRole('link', { name: 'Iniciar sesión' });
        expect(headerLoginLink).toHaveAttribute('href', '/login');
        expect(headerLoginLink).toHaveAttribute('target', '_blank');
        expect(headerLoginLink).toHaveAttribute('rel', 'noopener noreferrer');
        const heroRegisterLink = screen.getByRole('link', { name: 'Explorar registro' });
        expect(heroRegisterLink).toHaveAttribute('href', '/register');
        expect(heroRegisterLink).toHaveAttribute('target', '_blank');
        expect(heroRegisterLink).toHaveAttribute('rel', 'noopener noreferrer');
        const heroLoginLink = screen.getByRole('link', { name: 'Ya tengo una cuenta' });
        expect(heroLoginLink).toHaveAttribute('href', '/login');
        expect(heroLoginLink).toHaveAttribute('target', '_blank');
        expect(heroLoginLink).toHaveAttribute('rel', 'noopener noreferrer');
        expect(document.querySelectorAll('.public-brand-mark')).toHaveLength(2);
        expect([...document.querySelectorAll('.public-brand-mark')].map((mark) => mark.textContent)).toEqual(['M', 'M']);
        expect(screen.queryByText('UN MISMO HILO DE TRABAJO')).not.toBeInTheDocument();
        expect(screen.queryByText('IDENTIDAD / SEGURIDAD')).not.toBeInTheDocument();
        expect(screen.queryByText('Acceder a Mycroft')).not.toBeInTheDocument();
        expect(screen.queryByText(/verificación adicional por código/i)).not.toBeInTheDocument();
        expect(screen.getByText(`© ${new Date().getFullYear()} Mycroft`)).toBeInTheDocument();
    });

    it.each([
        { authMode: 'login' as const, label: 'Crear cuenta', destination: '/register', currentRoute: '/login' },
        { authMode: 'register' as const, label: 'Iniciar sesión', destination: '/login', currentRoute: '/register' },
    ])('composes the $authMode route with only the opposite navigation', ({ authMode, label, destination, currentRoute }) => {
        render(
            <MemoryRouter>
                <PublicHomePage authMode={authMode} heroContent={<div>Formulario de prueba</div>} />
            </MemoryRouter>,
        );

        expect(screen.getByText('Formulario de prueba')).toBeInTheDocument();
        expect(screen.queryByText('DEL PLAN A LO COTIDIANO')).not.toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'Una estructura para avanzar.' })).toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'La confianza empieza con la identidad.' })).toBeInTheDocument();
        expect(screen.getAllByRole('link', { name: label })).toHaveLength(2);
        expect(screen.getAllByRole('link', { name: label }).map((link) => link.getAttribute('href')))
            .toEqual([destination, destination]);
        expect(screen.getAllByRole('link', { name: label }).every((link) => link.getAttribute('target') === null))
            .toBe(true);
        expect(screen.getAllByRole('link').filter((link) => link.getAttribute('href') === currentRoute)).toHaveLength(0);
    });

    it('shows an unavailable message when the login service cannot be reached', async () => {
        const user = userEvent.setup();
        vi.spyOn(identityApi, 'login').mockRejectedValue(
            new IdentityApiError(0, 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.'),
        );
        renderApp('/login');

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(screen.getByRole('alert')).toHaveTextContent('No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
        expect(screen.getByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
    });
});