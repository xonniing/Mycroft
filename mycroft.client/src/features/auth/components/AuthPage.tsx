import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuthFlow } from '../hooks/useAuthFlow';

export function AuthPage() {
    const auth = useAuthFlow();
    const navigate = useNavigate();
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');

    async function submitCredentials(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        if (await auth.login(email, password)) {
            setPassword('');
            navigate('/dashboard', { replace: true });
        }
    }

    return (
        <main className="auth-shell">
            <aside className="auth-rail" aria-label="Mycroft">
                <a className="brand" href="/" aria-label="Mycroft, inicio">
                    <span className="brand-mark" aria-hidden="true">M</span>
                    <span>MYCROFT</span>
                </a>

                <div className="rail-content">
                    <p className="eyebrow">IDENTIDAD / ACCESO</p>
                    <h1>Tu espacio de trabajo empieza aquí.</h1>
                </div>

                <div className="rail-footer">
                    <span className="rail-seal" aria-hidden="true">M/</span>
                    <span>ACCESO SEGURO</span>
                </div>
            </aside>

            <section className="auth-content" aria-labelledby="auth-title">
                <div className="auth-content-top">
                    <span>MYCROFT <span className="top-divider">/</span> WORKSPACE</span>
                    <span className="connection-status"><span aria-hidden="true" /> CONEXIÓN SEGURA</span>
                </div>

                <div className="auth-form-wrap">
                    <p className="eyebrow form-kicker">ACCESO DE USUARIO</p>
                    <h2 id="auth-title">Iniciar sesión</h2>
                    <p className="form-intro">Introduce las credenciales de tu cuenta de Mycroft.</p>

                    <form className="auth-form" onSubmit={(event) => void submitCredentials(event)}>
                        <label className="field-label" htmlFor="email">Correo electrónico</label>
                        <input
                            id="email"
                            name="email"
                            type="email"
                            autoComplete="username"
                            autoCapitalize="none"
                            spellCheck={false}
                            value={email}
                            onChange={(event) => setEmail(event.target.value)}
                            placeholder="nombre@empresa.com"
                            required
                            disabled={auth.isPending}
                        />

                        <label className="field-label field-label-password" htmlFor="password">Contraseña</label>
                        <input
                            id="password"
                            name="password"
                            type="password"
                            autoComplete="current-password"
                            value={password}
                            onChange={(event) => setPassword(event.target.value)}
                            placeholder="Introduce tu contraseña"
                            required
                            disabled={auth.isPending}
                        />

                        {auth.errorMessage && <p className="form-error" role="alert">{auth.errorMessage}</p>}

                        <button className="primary-button" type="submit" disabled={auth.isPending}>
                            {auth.isPending ? 'Comprobando…' : 'Continuar'}
                            <span aria-hidden="true">→</span>
                        </button>
                    </form>

                    <div className="resend-row">
                        <span>¿No tienes una cuenta?</span>
                        <Link className="text-button" to="/register">Crear cuenta</Link>
                    </div>
                </div>

                <footer className="auth-footer">
                    <span>MYCROFT · ACCESO CORPORATIVO</span>
                    <span>01 / 01</span>
                </footer>
            </section>
        </main>
    );
}