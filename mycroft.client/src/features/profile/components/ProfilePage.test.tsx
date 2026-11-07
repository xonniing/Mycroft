import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ProfileApiError } from '../services/profileApi';
import { ProfilePage } from './ProfilePage';

const { useOwnProfile: mockUseOwnProfile } = vi.hoisted(() => ({ useOwnProfile: vi.fn() }));

vi.mock('../hooks/useOwnProfile', () => ({ useOwnProfile: mockUseOwnProfile }));

const profileResponse = { fullName: 'Ada Lovelace', email: 'ada@example.com' };
const retry = vi.fn();
let saveFullName: ReturnType<typeof vi.fn>;

function renderProfilePage() {
    return render(<MemoryRouter><ProfilePage /></MemoryRouter>);
}

describe('ProfilePage', () => {
    beforeEach(() => {
        saveFullName = vi.fn().mockResolvedValue(profileResponse);
        retry.mockReset();
        mockUseOwnProfile.mockReturnValue({
            data: profileResponse,
            isLoading: false,
            error: null,
            errorStatusCode: null,
            isSaving: false,
            saveFullName,
            retry,
        });
    });

    it('shows the server email as read-only and lets the user cancel name changes', async () => {
        const user = userEvent.setup();
        renderProfilePage();

        const fullName = screen.getByRole('textbox', { name: 'Nombre completo' });
        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toHaveValue('ada@example.com');
        expect(screen.getByRole('textbox', { name: 'Correo electrónico' })).toHaveAttribute('readonly');
        expect(fullName).toHaveAttribute('maxLength', '150');

        await user.clear(fullName);
        await user.type(fullName, 'Grace Hopper');
        await user.click(screen.getByRole('button', { name: 'Cancelar' }));

        expect(fullName).toHaveValue('Ada Lovelace');
        expect(screen.getByRole('button', { name: 'Guardar cambios' })).toBeDisabled();
    });

    it('saves the full name and confirms success', async () => {
        const user = userEvent.setup();
        renderProfilePage();

        const fullName = screen.getByRole('textbox', { name: 'Nombre completo' });
        await user.clear(fullName);
        await user.type(fullName, 'Grace Hopper');
        await user.click(screen.getByRole('button', { name: 'Guardar cambios' }));

        expect(saveFullName).toHaveBeenCalledWith('Grace Hopper');
        expect(await screen.findByRole('status')).toHaveTextContent('Cambios guardados.');
    });

    it('shows a field validation error after a 400 response and keeps the edit available', async () => {
        const user = userEvent.setup();
        saveFullName.mockRejectedValue(new ProfileApiError(400, 'No se pudo guardar el perfil.'));
        renderProfilePage();

        const fullName = screen.getByRole('textbox', { name: 'Nombre completo' });
        await user.clear(fullName);
        await user.type(fullName, 'Grace Hopper');
        await user.click(screen.getByRole('button', { name: 'Guardar cambios' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Escribe un nombre válido');
        expect(fullName).toHaveValue('Grace Hopper');
        expect(screen.getByRole('button', { name: 'Guardar cambios' })).toBeEnabled();
    });

    it('shows the session-specific message for a 401 while loading', () => {
        mockUseOwnProfile.mockReturnValue({
            data: null,
            isLoading: false,
            error: 'No se pudo cargar el perfil.',
            errorStatusCode: 401,
            isSaving: false,
            saveFullName,
            retry,
        });
        renderProfilePage();

        expect(screen.getByRole('alert')).toHaveTextContent('Tu sesión ya no es válida');
        expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toHaveAttribute('href', '/login');
    });
});