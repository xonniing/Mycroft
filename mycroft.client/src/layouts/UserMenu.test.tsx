import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes, useLocation } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionContext } from '../shared/auth/AuthSessionContext';
import { UserMenu } from './UserMenu';

const fetchMock = vi.fn<typeof fetch>();

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

function LocationProbe() {
    const location = useLocation();
    return <output data-testid="location">{location.pathname}</output>;
}

function renderMenu() {
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });
    return render(
        <QueryClientProvider client={queryClient}>
            <AuthSessionContext.Provider value={{
                accessToken: 'session-token',
                isAuthenticated: true,
                role: null,
                setAccessToken: vi.fn(),
                logout: vi.fn(),
            }}>
                <MemoryRouter initialEntries={['/tasks']}>
                    <Routes>
                        <Route path="*" element={<><UserMenu /><LocationProbe /></>} />
                    </Routes>
                </MemoryRouter>
            </AuthSessionContext.Provider>
        </QueryClientProvider>,
    );
}

describe('UserMenu', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('shows Usuario during profile loading and when profile loading fails', async () => {
        fetchMock.mockRejectedValue(new TypeError('network unavailable'));
        renderMenu();

        expect(screen.getByText('Usuario')).toBeInTheDocument();
        await waitFor(() => expect(fetchMock).toHaveBeenCalledWith('/api/v1/profile', expect.any(Object)));
        expect(await screen.findByText('Usuario')).toBeInTheDocument();
    });

    it('shows the server FullName and keeps the open panel outside layout flow', async () => {
        fetchMock.mockResolvedValue(createResponse(200, {
            fullName: 'Ada Lovelace',
            email: 'ada@example.com',
        }));
        renderMenu();
        const trigger = screen.getByRole('button', { name: 'Menú de usuario' });

        expect(await screen.findByText('Ada Lovelace')).toBeInTheDocument();
        await userEvent.click(trigger);

        const panel = screen.getByRole('menu', { name: 'Opciones de usuario' });
        expect(getComputedStyle(panel).position).toBe('absolute');
        expect(trigger).toHaveAttribute('aria-expanded', 'true');
        expect(screen.getByRole('menuitem', { name: 'Perfil' })).toBeInTheDocument();
        expect(screen.getByRole('menuitem', { name: 'Cerrar sesión' })).toBeInTheDocument();

        fireEvent.keyDown(panel, { key: 'Escape' });
        expect(screen.queryByRole('menu')).not.toBeInTheDocument();
        expect(trigger).toHaveFocus();
    });

    it('supports arrow-key navigation, profile navigation and logout', async () => {
        const logout = vi.fn();
        fetchMock.mockResolvedValue(createResponse(200, { fullName: 'Ada Lovelace', email: 'ada@example.com' }));
        const queryClient = new QueryClient({
            defaultOptions: { queries: { retry: false, gcTime: 0 } },
        });
        const user = userEvent.setup();
        render(
            <QueryClientProvider client={queryClient}>
                <AuthSessionContext.Provider value={{
                    accessToken: 'session-token',
                    isAuthenticated: true,
                    role: null,
                    setAccessToken: vi.fn(),
                    logout,
                }}>
                    <MemoryRouter initialEntries={['/tasks']}>
                        <Routes>
                            <Route path="*" element={<><UserMenu /><LocationProbe /></>} />
                        </Routes>
                    </MemoryRouter>
                </AuthSessionContext.Provider>
            </QueryClientProvider>,
        );

        const trigger = screen.getByRole('button', { name: 'Menú de usuario' });
        await user.click(trigger);
        const profileLink = screen.getByRole('menuitem', { name: 'Perfil' });
        const logoutButton = screen.getByRole('menuitem', { name: 'Cerrar sesión' });
        expect(profileLink).toHaveFocus();

        await user.keyboard('{ArrowDown}');
        expect(logoutButton).toHaveFocus();
        await user.keyboard('{ArrowUp}');
        expect(profileLink).toHaveFocus();
        await user.click(profileLink);
        expect(screen.getByTestId('location')).toHaveTextContent('/profile');
        expect(screen.queryByRole('menu')).not.toBeInTheDocument();

        await user.click(trigger);
        await user.click(screen.getByRole('menuitem', { name: 'Cerrar sesión' }));
        expect(logout).toHaveBeenCalledOnce();
        await waitFor(() => expect(screen.getByTestId('location')).toHaveTextContent('/login'));
    });
});