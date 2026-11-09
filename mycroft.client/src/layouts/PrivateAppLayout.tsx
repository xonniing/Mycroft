import { useEffect, useRef, useState } from 'react';
import { Link, Navigate, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { useAuthSession } from '../shared/auth/AuthSessionContext';
import { QuickCreateTaskButton } from '../features/tasks/components/QuickCreateTaskButton';
import { PrivateNavigation } from './PrivateNavigation';
import { UserMenu } from './UserMenu';
import './PrivateAppLayout.css';

const REGISTRATION_TOAST_MESSAGE = 'Registro completado';

function hasRegistrationToast(state: unknown): boolean {
    return typeof state === 'object'
        && state !== null
        && 'toastMessage' in state
        && state.toastMessage === REGISTRATION_TOAST_MESSAGE;
}

export function PrivateAppLayout() {
    const { isAuthenticated } = useAuthSession();
    const location = useLocation();
    const navigate = useNavigate();
    const hasConsumedToast = useRef(false);
    const [toastMessage, setToastMessage] = useState<string | null>(
        () => hasRegistrationToast(location.state) ? REGISTRATION_TOAST_MESSAGE : null,
    );

    useEffect(() => {
        if (toastMessage !== null && !hasConsumedToast.current) {
            hasConsumedToast.current = true;
            navigate(`${location.pathname}${location.search}${location.hash}`, {
                replace: true,
                state: null,
            });
        }
    }, [location.hash, location.pathname, location.search, navigate, toastMessage]);

    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    return (
        <div className="private-app">
            <header className="private-header">
                <Link className="private-brand" to="/dashboard" aria-label="Mycroft, ir a Home">
                    <span className="private-brand__mark" aria-hidden="true">M</span>
                    <span>MYCROFT <span className="private-brand__divider">/</span> WORKSPACE</span>
                </Link>
                <PrivateNavigation />
                <div className="private-header__actions">
                    <QuickCreateTaskButton />
                </div>
                <UserMenu />
            </header>
            <main className="private-content">
                <Outlet />
            </main>
            {toastMessage !== null && (
                <div className="private-toast" role="status" aria-live="polite">
                    <span>{toastMessage}</span>
                    <button
                        type="button"
                        aria-label="Cerrar notificación"
                        onClick={() => setToastMessage(null)}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
            )}
        </div>
    );
}