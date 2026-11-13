import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Link, MemoryRouter, Route, Routes, useLocation } from 'react-router-dom';
import { describe, expect, it } from 'vitest';
import { PrivateNavigation } from './PrivateNavigation';

function LocationProbe() {
    const location = useLocation();
    return <output data-testid="location">{location.pathname}</output>;
}

function renderNavigation(initialPath = '/dashboard') {
    return render(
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
        </MemoryRouter>,
    );
}

describe('PrivateNavigation', () => {
    it('opens a menu with exactly the task and trash routes', async () => {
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
        expect(screen.getByRole('menuitem', { name: 'Tareas' })).toHaveAttribute('href', '/tasks');
        expect(screen.getByRole('menuitem', { name: 'Papelera' })).toHaveAttribute('href', '/tasks/trash');
        expect(screen.getByRole('menuitem', { name: 'Tareas' })).toHaveFocus();
    });

    it('supports keyboard activation, menu navigation, and returning focus on Escape', async () => {
        const user = userEvent.setup();
        renderNavigation();

        const trigger = screen.getByRole('button', { name: 'Tareas' });
        trigger.focus();
        await user.keyboard('{Enter}');

        const tasksItem = screen.getByRole('menuitem', { name: 'Tareas' });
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
        ['/tasks', 'Tareas'],
        ['/tasks/example/history', 'Tareas'],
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