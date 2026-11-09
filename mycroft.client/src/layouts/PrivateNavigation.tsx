import { NavLink, useMatch } from 'react-router-dom';
import './PrivateNavigation.css';

const NAVIGATION_ITEMS = [
    { to: '/dashboard', label: 'Home', end: true },
    { to: '/tasks', label: 'Tareas', end: false },
    { to: '/calendar', label: 'Calendario', end: true },
    { to: '/time-tracking', label: 'Control horario', end: true },
] as const;

export function PrivateNavigation() {
    const isTasksSectionActive = useMatch({ path: '/tasks', end: false }) !== null;

    return (
        <nav className="private-navigation" aria-label="Navegación principal">
            {NAVIGATION_ITEMS.map(item => item.to === '/tasks' ? (
                <div key={item.to} className="private-navigation__task-section">
                    <NavLink
                        to={item.to}
                        end={item.end}
                        className={({ isActive }) => `private-navigation__link${isActive ? ' is-active' : ''}`}
                    >
                        {item.label}
                    </NavLink>
                    {isTasksSectionActive && (
                        <NavLink
                            to="/tasks/trash"
                            className={({ isActive }) => `private-navigation__sublink${isActive ? ' is-active' : ''}`}
                        >
                            Papelera
                        </NavLink>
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