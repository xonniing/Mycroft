import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes, useLocation } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import { AuthSessionContext } from '../../../shared/auth/AuthSessionContext';
import { ProjectManagementRoute } from './ProjectManagementRoute';

vi.mock('./ProjectManagementPage', () => ({
    ProjectManagementPage: () => <h1>Gestión de proyectos autorizada</h1>,
}));

function LocationProbe() {
    const location = useLocation();
    return <output data-testid="location">{location.pathname}</output>;
}

function renderRoute(role: 1 | 2 | 3 | null) {
    return render(
        <AuthSessionContext.Provider value={{
            accessToken: 'session-token',
            isAuthenticated: true,
            role,
            setAccessToken: vi.fn(),
            logout: vi.fn(),
        }}>
            <MemoryRouter initialEntries={['/projects']}>
                <Routes>
                    <Route path="/projects" element={<ProjectManagementRoute />} />
                    <Route path="/dashboard" element={<><span>Dashboard</span><LocationProbe /></>} />
                </Routes>
            </MemoryRouter>
        </AuthSessionContext.Provider>,
    );
}

describe('ProjectManagementRoute', () => {
    it.each([2, 3] as const)('allows role %s to open project management', role => {
        renderRoute(role);

        expect(screen.getByRole('heading', { name: 'Gestión de proyectos autorizada' })).toBeInTheDocument();
    });

    it.each([1, null] as const)('redirects role %s away from project management', role => {
        renderRoute(role);

        expect(screen.getByText('Dashboard')).toBeInTheDocument();
        expect(screen.getByTestId('location')).toHaveTextContent('/dashboard');
    });
});