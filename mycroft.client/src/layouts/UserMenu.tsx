import { useEffect, useRef, useState } from 'react';
import { useNavigate, useLocation, Link } from 'react-router-dom';
import { useOwnProfile } from '../features/profile/hooks/useOwnProfile';
import { useAuthSession } from '../shared/auth/AuthSessionContext';
import './UserMenu.css';

export function UserMenu() {
    const { logout } = useAuthSession();
    const profileQuery = useOwnProfile();
    const navigate = useNavigate();
    const location = useLocation();
    const menuRef = useRef<HTMLDivElement>(null);
    const triggerRef = useRef<HTMLButtonElement>(null);
    const firstItemRef = useRef<HTMLAnchorElement>(null);
    const [isOpen, setIsOpen] = useState(false);

    useEffect(() => {
        if (!isOpen) {
            return;
        }

        firstItemRef.current?.focus();

        function closeOnOutsideClick(event: PointerEvent): void {
            if (event.target instanceof Node && !menuRef.current?.contains(event.target)) {
                setIsOpen(false);
            }
        }

        document.addEventListener('pointerdown', closeOnOutsideClick);
        return () => document.removeEventListener('pointerdown', closeOnOutsideClick);
    }, [isOpen]);

    useEffect(() => setIsOpen(false), [location.pathname]);

    function handleKeyDown(event: React.KeyboardEvent<HTMLDivElement>): void {
        if (event.key === 'Escape' && isOpen) {
            setIsOpen(false);
            triggerRef.current?.focus();
            return;
        }

        if (!isOpen || !['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(event.key)) {
            return;
        }

        const menuItems = menuRef.current?.querySelectorAll<HTMLElement>('[role="menuitem"]');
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

    function handleLogout(): void {
        logout();
        navigate('/login', { replace: true });
    }

    const fullName = profileQuery.data?.fullName || 'Usuario';

    return (
        <div className="user-menu" ref={menuRef} onKeyDown={handleKeyDown}>
            <button
                ref={triggerRef}
                className="user-menu__trigger"
                type="button"
                aria-label="Menú de usuario"
                aria-haspopup="menu"
                aria-expanded={isOpen}
                onClick={() => setIsOpen(open => !open)}
            >
                <span className="user-menu__avatar" aria-hidden="true">{fullName.charAt(0).toUpperCase()}</span>
                <span className="user-menu__label" title={fullName}>{fullName}</span>
                <span className="user-menu__chevron" aria-hidden="true">⌄</span>
            </button>
            {isOpen && (
                <div className="user-menu__panel" role="menu" aria-label="Opciones de usuario">
                    <Link ref={firstItemRef} role="menuitem" to="/profile">Perfil</Link>
                    <button type="button" role="menuitem" onClick={handleLogout}>Cerrar sesión</button>
                </div>
            )}
        </div>
    );
}