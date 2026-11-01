import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import './PublicHomePage.css';

interface PublicHomePageProps {
    authMode?: 'login' | 'register';
    heroContent?: ReactNode;
}

export function PublicHomePage({ authMode, heroContent }: PublicHomePageProps) {
    const oppositeRoute = authMode === 'login'
        ? { href: '/register', label: 'Crear cuenta' }
        : authMode === 'register'
            ? { href: '/login', label: 'Iniciar sesión' }
            : null;

    return (
        <main className="public-home">
            <header className="public-header">
                <Link className="public-brand" to="/" aria-label="Mycroft, inicio">
                    <span className="public-brand-mark" aria-hidden="true">M</span>
                    <span>MYCROFT</span>
                </Link>
                <nav className="public-navigation" aria-label="Navegación principal">
                    {oppositeRoute ? (
                        <Link className="public-register-link" to={oppositeRoute.href}>
                            {oppositeRoute.label} <span aria-hidden="true">→</span>
                        </Link>
                    ) : (
                        <>
                            <Link className="public-login-link" to="/login" target="_blank" rel="noopener noreferrer">
                                Iniciar sesión
                            </Link>
                            <Link
                                className="public-register-link"
                                to="/register"
                                target="_blank"
                                rel="noopener noreferrer"
                            >
                                Crear cuenta <span aria-hidden="true">→</span>
                            </Link>
                        </>
                    )}
                </nav>
            </header>

            <section className="public-hero" aria-labelledby="public-home-title">
                <div className="public-hero-copy">
                    <p className="public-eyebrow">UN ESPACIO PARA EL TRABAJO DE TU EQUIPO</p>
                    <h1 id="public-home-title">Mycroft</h1>
                    <p className="public-hero-lede">Trabajo claro. Equipos en movimiento.</p>
                    <p className="public-hero-description">
                        Una plataforma pensada para dar estructura a proyectos, tareas y tiempo de trabajo.
                    </p>
                    <div className="public-hero-actions">
                        {oppositeRoute ? (
                            <Link className="public-primary-action" to={oppositeRoute.href}>
                                {oppositeRoute.label} <span aria-hidden="true">→</span>
                            </Link>
                        ) : (
                            <>
                                <Link
                                    className="public-primary-action"
                                    to="/register"
                                    target="_blank"
                                    rel="noopener noreferrer"
                                >
                                    Explorar registro <span aria-hidden="true">→</span>
                                </Link>
                                <Link
                                    className="public-secondary-action"
                                    to="/login"
                                    target="_blank"
                                    rel="noopener noreferrer"
                                >
                                    Ya tengo una cuenta
                                </Link>
                            </>
                        )}
                    </div>
                </div>

                {heroContent !== undefined ? (
                    <div className="public-hero-slot">{heroContent}</div>
                ) : (
                    <div className="workflow-visual" aria-hidden="true">
                        <div className="workflow-heading">
                            <span>DEL PLAN A LO COTIDIANO</span>
                            <span>01—03</span>
                        </div>
                        <div className="workflow-stages">
                            <div className="workflow-stage workflow-stage-blue">
                                <span className="workflow-index">01</span>
                                <span className="workflow-stage-title">Proyectos</span>
                                <span className="workflow-stage-label">ORGANIZAR</span>
                            </div>
                            <div className="workflow-stage workflow-stage-peach">
                                <span className="workflow-index">02</span>
                                <span className="workflow-stage-title">Tareas</span>
                                <span className="workflow-stage-label">AVANZAR</span>
                            </div>
                            <div className="workflow-stage workflow-stage-yellow">
                                <span className="workflow-index">03</span>
                                <span className="workflow-stage-title">Tiempo</span>
                                <span className="workflow-stage-label">ENTENDER</span>
                            </div>
                        </div>
                    </div>
                )}
            </section>

            <section className="public-capabilities" aria-labelledby="capabilities-title">
                <div className="capabilities-heading">
                    <p className="public-eyebrow">EL PROPÓSITO DE MYCROFT</p>
                    <h2 id="capabilities-title">Una estructura para avanzar.</h2>
                    <p>Las capacidades se incorporan progresivamente a la plataforma.</p>
                </div>
                <div className="capability-list">
                    <div className="capability-row">
                        <span className="capability-number">01</span>
                        <h3>Proyectos y tareas</h3>
                        <p>Un marco común para organizar el trabajo del equipo.</p>
                        <span className="capability-accent capability-accent-green" aria-hidden="true" />
                    </div>
                    <div className="capability-row">
                        <span className="capability-number">02</span>
                        <h3>Tiempo y avances</h3>
                        <p>Más claridad sobre el esfuerzo y el progreso.</p>
                        <span className="capability-accent capability-accent-coral" aria-hidden="true" />
                    </div>
                    <div className="capability-row">
                        <span className="capability-number">03</span>
                        <h3>Trabajo conectado</h3>
                        <p>Una base para colaborar con las herramientas del equipo.</p>
                        <span className="capability-accent capability-accent-lime" aria-hidden="true" />
                    </div>
                </div>
            </section>

            <section className="public-security" aria-labelledby="security-title">
                <div className="security-content">
                    <h2 id="security-title">La confianza empieza con la identidad.</h2>
                    <p>Cada sesión se inicia con credenciales personales y un token de acceso de duración limitada.</p>
                </div>
            </section>

            <footer className="public-footer">
                <Link className="public-brand public-footer-brand" to="/" aria-label="Mycroft, inicio">
                    <span className="public-brand-mark" aria-hidden="true">M</span>
                    <span>MYCROFT</span>
                </Link>
                <span className="footer-copyright">© {new Date().getFullYear()} Mycroft</span>
                <span className="public-footer-tagline">PROYECTOS · EQUIPOS · TIEMPO</span>
            </footer>
        </main>
    );
}