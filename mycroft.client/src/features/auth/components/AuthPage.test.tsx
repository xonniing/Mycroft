import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { IdentityApiError, identityApi } from '../services/identityApi';
import { AuthPage } from './AuthPage';

describe('AuthPage', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
    });

    afterEach(() => {
        vi.useRealTimers();
    });

    it('renders credential fields and starts the OTP step after login', async () => {
        const user = userEvent.setup();
        const login = vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        render(<AuthPage />);

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(login).toHaveBeenCalledWith({ email: 'person@example.com', password: 'password' });
        expect(screen.getByRole('heading', { name: 'Confirma tu acceso' })).toBeInTheDocument();
        expect(screen.getByText('person@example.com')).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /Reenviar en 60 s/ })).toBeDisabled();
    });

    it('shows a generic authorization message when credentials are rejected', async () => {
        const user = userEvent.setup();
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        render(<AuthPage />);

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'wrong');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));

        expect(screen.getByRole('alert')).toHaveTextContent('Usuario no autorizado');
        expect(screen.getByRole('heading', { name: 'Iniciar sesión' })).toBeInTheDocument();
    });

    it('filters OTP input to six digits and completes authentication', async () => {
        const user = userEvent.setup();
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        const verifyOtp = vi.spyOn(identityApi, 'verifyOtp').mockResolvedValue({ accessToken: 'session-token' });
        render(<AuthPage />);

        await user.type(screen.getByRole('textbox', { name: 'Correo electrónico' }), 'person@example.com');
        await user.type(screen.getByLabelText('Contraseña'), 'password');
        await user.click(screen.getByRole('button', { name: /Continuar/ }));
        const codeInput = screen.getByRole('textbox', { name: 'Código de verificación' });
        await user.type(codeInput, '12a34567');

        expect(codeInput).toHaveValue('123456');
        await user.click(screen.getByRole('button', { name: /Verificar código/ }));

        expect(verifyOtp).toHaveBeenCalledWith({ challengeId: 'challenge-1', code: '123456' });
        expect(screen.getByRole('heading', { name: 'Sesión iniciada' })).toBeInTheDocument();
        expect(screen.queryByText('session-token')).not.toBeInTheDocument();
    });
});