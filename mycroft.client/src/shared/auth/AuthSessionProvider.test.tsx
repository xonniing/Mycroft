import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter, Link, Route, Routes } from 'react-router-dom';
import { describe, expect, it } from 'vitest';
import { AuthSessionProvider } from './AuthSessionProvider';
import { useAuthSession } from './AuthSessionContext';

function LoginRoute() {
    const { setAccessToken } = useAuthSession();

    return (
        <>
            <button onClick={() => setAccessToken('session-token')}>Authenticate</button>
            <Link to="/dashboard">Open dashboard</Link>
        </>
    );
}

function DashboardRoute() {
    const { accessToken, isAuthenticated } = useAuthSession();

    return (
        <>
            <output data-testid="access-token">{accessToken}</output>
            <output data-testid="authenticated">{String(isAuthenticated)}</output>
        </>
    );
}

function SessionControls() {
    const { accessToken, isAuthenticated, setAccessToken, logout } = useAuthSession();

    return (
        <>
            <output data-testid="access-token">{accessToken}</output>
            <output data-testid="authenticated">{String(isAuthenticated)}</output>
            <button onClick={() => setAccessToken('session-token')}>Authenticate</button>
            <button onClick={logout}>Logout</button>
        </>
    );
}

describe('AuthSessionProvider', () => {
    it('keeps the session available while navigating between routes', () => {
        render(
            <AuthSessionProvider>
                <MemoryRouter initialEntries={['/login']}>
                    <Routes>
                        <Route path="/login" element={<LoginRoute />} />
                        <Route path="/dashboard" element={<DashboardRoute />} />
                    </Routes>
                </MemoryRouter>
            </AuthSessionProvider>,
        );

        fireEvent.click(screen.getByRole('button', { name: 'Authenticate' }));
        fireEvent.click(screen.getByRole('link', { name: 'Open dashboard' }));

        expect(screen.getByTestId('access-token')).toHaveTextContent('session-token');
        expect(screen.getByTestId('authenticated')).toHaveTextContent('true');
    });

    it('starts empty in a new provider instance', () => {
        const firstMount = render(
            <AuthSessionProvider>
                <SessionControls />
            </AuthSessionProvider>,
        );

        fireEvent.click(screen.getByRole('button', { name: 'Authenticate' }));
        expect(screen.getByTestId('authenticated')).toHaveTextContent('true');

        firstMount.unmount();
        render(
            <AuthSessionProvider>
                <SessionControls />
            </AuthSessionProvider>,
        );

        expect(screen.getByTestId('access-token')).toBeEmptyDOMElement();
        expect(screen.getByTestId('authenticated')).toHaveTextContent('false');
    });

    it('clears the token and authentication state on logout', () => {
        render(
            <AuthSessionProvider>
                <SessionControls />
            </AuthSessionProvider>,
        );

        fireEvent.click(screen.getByRole('button', { name: 'Authenticate' }));
        fireEvent.click(screen.getByRole('button', { name: 'Logout' }));

        expect(screen.getByTestId('access-token')).toBeEmptyDOMElement();
        expect(screen.getByTestId('authenticated')).toHaveTextContent('false');
    });
});