import { Navigate, useNavigate } from 'react-router-dom';
import { useAuthSession } from '../../../shared/auth/AuthSessionProvider';
import './SessionDashboardPlaceholder.css';

export function SessionDashboardPlaceholder() {
    const { isAuthenticated, logout } = useAuthSession();
    const navigate = useNavigate();

    function handleLogout(): void {
        logout();
        navigate('/login', { replace: true });
    }

    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    return (
        <main className="session-dashboard" aria-labelledby="session-dashboard-title">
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