import { useEffect, useRef, useState } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router-dom';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import './SessionDashboardPlaceholder.css';

const REGISTRATION_TOAST_MESSAGE = 'Registro completado';

function hasRegistrationToast(state: unknown): boolean {
    return typeof state === 'object'
        && state !== null
        && 'toastMessage' in state
        && state.toastMessage === REGISTRATION_TOAST_MESSAGE;
}

export function SessionDashboardPlaceholder() {
    const { isAuthenticated, logout } = useAuthSession();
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

    function handleLogout(): void {
        logout();
        navigate('/login', { replace: true });
    }

    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    return (
        <main className="session-dashboard" aria-labelledby="session-dashboard-title">
            {toastMessage !== null && (
                <div
                    role="status"
                    aria-live="polite"
                    style={{
                        position: 'fixed',
                        zIndex: 10,
                        top: '20px',
                        right: '20px',
                        display: 'flex',
                        maxWidth: 'calc(100vw - 40px)',
                        alignItems: 'center',
                        gap: '16px',
                        borderLeft: '4px solid #cf785e',
                        padding: '14px 16px',
                        color: '#1c302b',
                        background: '#fff',
                        boxShadow: '0 8px 28px rgba(28, 48, 43, 0.18)',
                    }}
                >
                    <span>{toastMessage}</span>
                    <button
                        type="button"
                        aria-label="Cerrar notificación"
                        onClick={() => setToastMessage(null)}
                        style={{
                            border: 0,
                            padding: '4px',
                            color: 'inherit',
                            background: 'transparent',
                            cursor: 'pointer',
                            fontSize: '20px',
                            lineHeight: 1,
                        }}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
            )}
            <header className="session-dashboard__header">
                <span className="session-dashboard__mark" aria-hidden="true">M</span>
                <span>MYCROFT <span className="session-dashboard__divider">/</span> WORKSPACE</span>
            </header>

            <section className="session-dashboard__content">
                <p className="session-dashboard__eyebrow">SESIÓN ACTIVA</p>
                <h1 id="session-dashboard-title">Acceso confirmado</h1>
                <p>Tu espacio de trabajo estará disponible próximamente.</p>
                <button className="session-dashboard__logout" type="button" onClick={handleLogout}>
                    Cerrar sesión
                </button>
            </section>
        </main>
    );
}