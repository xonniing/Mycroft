import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Link, MemoryRouter, Route, Routes, useLocation } from 'react-router-dom';
import { describe, expect, it } from 'vitest';
import { AuthSessionContext } from '../shared/auth/AuthSessionContext';
import { PrivateNavigation } from './PrivateNavigation';

function LocationProbe() {
    const location = useLocation();
    return <output data-testid="location">{location.pathname}</output>;
}

function renderNavigation(initialPath = '/dashboard', role: 1 | 2 | 3 | null = 1) {
    return render(
        <AuthSessionContext.Provider value={{
            accessToken: 'session-token',
            isAuthenticated: true,
            role,
            setAccessToken: () => undefined,
            logout: () => undefined,
        }}>
            <MemoryRouter initialEntries={[initialPath]}>
                <Routes>
                    <Route
                        path="*"
                        element={(
                            <>
                                <PrivateNavigation />
                                <button type="button">Outside</button>
                                <Link to="/calendar">Navigate elsewhere</Link>
                                <LocationProbe />
                            </>
                        )}
                    />
                </Routes>
            </MemoryRouter>
        </AuthSessionContext.Provider>,
    );
}

describe('PrivateNavigation', () => {
    it('shows Board and navigates to the calendar route', async () => {
        const user = userEvent.setup();
        renderNavigation();

        const boardLink = screen.getByRole('link', { name: 'Board' });
        expect(boardLink).toHaveAttribute('href', '/calendar');
        expect(screen.queryByRole('link', { name: 'Calendario' })).not.toBeInTheDocument();

        await user.click(boardLink);

        expect(screen.getByTestId('location')).toHaveTextContent('/calendar');
    });

    it('opens a menu with task and trash routes for regular users', async () => {
        const user = userEvent.setup();
        renderNavigation();

        const trigger = screen.getByRole('button', { name: 'Tareas' });
        expect(trigger).toHaveAttribute('aria-haspopup', 'menu');
        expect(trigger).toHaveAttribute('aria-expanded', 'false');
        expect(screen.queryByRole('link', { name: 'Papelera' })).not.toBeInTheDocument();

        await user.click(trigger);

        expect(trigger).toHaveAttribute('aria-expanded', 'true');
        const menu = screen.getByRole('menu', { name: 'Opciones de Tareas' });
        expect(getComputedStyle(menu).position).toBe('absolute');
        expect(screen.getAllByRole('menuitem')).toHaveLength(2);
        expect(screen.getByRole('menuitem', { name: 'Gestión de Tareas' })).toHaveAttribute('href', '/tasks');
        expect(screen.getByRole('menuitem', { name: 'Papelera' })).toHaveAttribute('href', '/tasks/trash');
        expect(screen.getByRole('menuitem', { name: 'Gestión de Tareas' })).toHaveFocus();
    });

    it('shows project management between tasks and trash only for managers and admins', async () => {
        const user = userEvent.setup();
        renderNavigation('/projects', 2);

        await user.click(screen.getByRole('button', { name: 'Tareas' }));

        expect(screen.getAllByRole('menuitem').map(item => item.textContent)).toEqual([
            'Gestión de Tareas',
            'Gestión de proyectos',
            'Papelera',
        ]);
        expect(screen.getByRole('menuitem', { name: 'Gestión de proyectos' })).toHaveAttribute('href', '/projects');
        expect(screen.getByRole('menuitem', { name: 'Gestión de proyectos' })).toHaveAttribute('aria-current', 'page');
        expect(screen.getByRole('button', { name: 'Tareas' })).toHaveClass('is-active');

        renderNavigation('/dashboard', 3);
        await user.click(screen.getAllByRole('button', { name: 'Tareas' })[1]);
        expect(screen.getAllByRole('menuitem')).toHaveLength(3);
    });

    it('supports keyboard activation, menu navigation, and returning focus on Escape', async () => {
        const user = userEvent.setup();
        renderNavigation();

        const trigger = screen.getByRole('button', { name: 'Tareas' });
        trigger.focus();
        await user.keyboard('{Enter}');

        const tasksItem = screen.getByRole('menuitem', { name: 'Gestión de Tareas' });
        const trashItem = screen.getByRole('menuitem', { name: 'Papelera' });
        expect(tasksItem).toHaveFocus();

        await user.keyboard('{ArrowDown}');
        expect(trashItem).toHaveFocus();
        await user.keyboard('{ArrowUp}');
        expect(tasksItem).toHaveFocus();
        await user.keyboard('{End}');
        expect(trashItem).toHaveFocus();
        await user.keyboard('{Home}');
        expect(tasksItem).toHaveFocus();
        await user.keyboard('{Escape}');

        expect(screen.queryByRole('menu')).not.toBeInTheDocument();
        expect(trigger).toHaveAttribute('aria-expanded', 'false');
        expect(trigger).toHaveFocus();

        await user.keyboard(' ');
        expect(screen.getByRole('menu')).toBeInTheDocument();
    });

    it('closes on outside click, route change, and option selection', async () => {
        const user = userEvent.setup();
        const { unmount } = renderNavigation();

        await user.click(screen.getByRole('button', { name: 'Tareas' }));
        await user.click(screen.getByRole('button', { name: 'Outside' }));
        expect(screen.queryByRole('menu')).not.toBeInTheDocument();

        await user.click(screen.getByRole('button', { name: 'Tareas' }));
        await user.click(screen.getByRole('link', { name: 'Navigate elsewhere' }));
        expect(screen.getByTestId('location')).toHaveTextContent('/calendar');
        expect(screen.queryByRole('menu')).not.toBeInTheDocument();

        unmount();
        renderNavigation();
        await user.click(screen.getByRole('button', { name: 'Tareas' }));
        await user.click(screen.getByRole('menuitem', { name: 'Papelera' }));
        expect(screen.getByTestId('location')).toHaveTextContent('/tasks/trash');
        expect(screen.queryByRole('menu')).not.toBeInTheDocument();
    });

    it.each([
        ['/tasks', 'Gestión de Tareas'],
        ['/tasks/example/history', 'Gestión de Tareas'],
        ['/tasks/trash', 'Papelera'],
    ])('marks %s as the active task option', async (path, activeOption) => {
        const user = userEvent.setup();
        renderNavigation(path);

        const trigger = screen.getByRole('button', { name: 'Tareas' });
        expect(trigger).toHaveClass('is-active');
        await user.click(trigger);

        expect(screen.getByRole('menuitem', { name: activeOption })).toHaveAttribute('aria-current', 'page');
        expect(screen.getAllByRole('menuitem').filter(item => item.hasAttribute('aria-current'))).toHaveLength(1);
    });
});