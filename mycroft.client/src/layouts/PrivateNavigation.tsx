import { useEffect, useRef, useState, type KeyboardEvent } from 'react';
import { Link, NavLink, useLocation, useMatch } from 'react-router-dom';
import { useAuthSession } from '../shared/auth/AuthSessionContext';
import './PrivateNavigation.css';

const NAVIGATION_ITEMS = [
    { to: '/dashboard', label: 'Home', end: true },
    { to: '/tasks', label: 'Tareas', end: false },
    { to: '/calendar', label: 'Calendario', end: true },
    { to: '/time-tracking', label: 'Control horario', end: true },
] as const;

export function PrivateNavigation() {
    const { role } = useAuthSession();
    const canManageProjects = role === 2 || role === 3;
    const isProjectManagementRouteActive = useMatch({ path: '/projects', end: true }) !== null;
    const isTasksSectionActive = useMatch({ path: '/tasks', end: false }) !== null
        || isProjectManagementRouteActive;
    const isTasksRouteActive = useMatch({ path: '/tasks', end: true }) !== null;
    const isTaskHistoryRouteActive = useMatch({ path: '/tasks/:taskId/history', end: true }) !== null;
    const isTasksPageActive = isTasksRouteActive || isTaskHistoryRouteActive;
    const isTrashPageActive = useMatch({ path: '/tasks/trash', end: true }) !== null;
    const location = useLocation();
    const taskMenuRef = useRef<HTMLDivElement>(null);
    const taskTriggerRef = useRef<HTMLButtonElement>(null);
    const firstItemRef = useRef<HTMLAnchorElement>(null);
    const [isTasksMenuOpen, setIsTasksMenuOpen] = useState(false);

    useEffect(() => {
        if (!isTasksMenuOpen) {
            return;
        }

        firstItemRef.current?.focus();

        function closeOnOutsideClick(event: PointerEvent): void {
            if (event.target instanceof Node && !taskMenuRef.current?.contains(event.target)) {
                setIsTasksMenuOpen(false);
            }
        }

        document.addEventListener('pointerdown', closeOnOutsideClick);
        return () => document.removeEventListener('pointerdown', closeOnOutsideClick);
    }, [isTasksMenuOpen]);

    useEffect(() => setIsTasksMenuOpen(false), [location.pathname]);

    function handleKeyDown(event: KeyboardEvent<HTMLDivElement>): void {
        if (event.key === 'Escape' && isTasksMenuOpen) {
            setIsTasksMenuOpen(false);
            taskTriggerRef.current?.focus();
            return;
        }

        if (!isTasksMenuOpen || !['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(event.key)) {
            return;
        }

        const menuItems = taskMenuRef.current?.querySelectorAll<HTMLElement>('[role="menuitem"]');
        if (menuItems === undefined || menuItems.length === 0) {
            return;
        }

        event.preventDefault();
        const currentIndex = Array.from(menuItems).indexOf(document.activeElement as HTMLElement);
        const nextIndex = event.key === 'Home'
            ? 0
            : event.key === 'End'
                ? menuItems.length - 1
                : (currentIndex + (event.key === 'ArrowDown' ? 1 : -1) + menuItems.length) % menuItems.length;
        menuItems[nextIndex].focus();
    }

    return (
        <nav className="private-navigation" aria-label="Navegación principal">
            {NAVIGATION_ITEMS.map(item => item.to === '/tasks' ? (
                <div
                    key={item.to}
                    ref={taskMenuRef}
                    className="private-navigation__task-section"
                    onKeyDown={handleKeyDown}
                >
                    <button
                        ref={taskTriggerRef}
                        type="button"
                        className={`private-navigation__task-trigger${isTasksSectionActive ? ' is-active' : ''}`}
                        aria-haspopup="menu"
                        aria-expanded={isTasksMenuOpen}
                        onClick={() => setIsTasksMenuOpen(open => !open)}
                    >
                        {item.label}
                        <span className="private-navigation__task-chevron" aria-hidden="true">⌄</span>
                    </button>
                    {isTasksMenuOpen && (
                        <div className="private-navigation__task-menu" role="menu" aria-label="Opciones de Tareas">
                            <Link
                                ref={firstItemRef}
                                role="menuitem"
                                to="/tasks"
                                aria-current={isTasksPageActive ? 'page' : undefined}
                                className={`private-navigation__task-menu-item${isTasksPageActive ? ' is-active' : ''}`}
                                onClick={() => setIsTasksMenuOpen(false)}
                            >
                                Gestión de Tareas
                            </Link>
                            {canManageProjects && (
                                <Link
                                    role="menuitem"
                                    to="/projects"
                                    aria-current={isProjectManagementRouteActive ? 'page' : undefined}
                                    className={`private-navigation__task-menu-item${isProjectManagementRouteActive ? ' is-active' : ''}`}
                                    onClick={() => setIsTasksMenuOpen(false)}
                                >
                                    Gestión de proyectos
                                </Link>
                            )}
                            <Link
                                role="menuitem"
                                to="/tasks/trash"
                                aria-current={isTrashPageActive ? 'page' : undefined}
                                className={`private-navigation__task-menu-item${isTrashPageActive ? ' is-active' : ''}`}
                                onClick={() => setIsTasksMenuOpen(false)}
                            >
                                Papelera
                            </Link>
                        </div>
                    )}
                </div>
            ) : (
                <NavLink
                    key={item.to}
                    to={item.to}
                    end={item.end}
                    className={({ isActive }) => `private-navigation__link${isActive ? ' is-active' : ''}`}
                >
                    {item.label}
                </NavLink>
            ))}
        </nav>
    );
}