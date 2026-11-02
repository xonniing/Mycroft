import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuthFlow } from '../hooks/useAuthFlow';
import { AuthLayout } from './AuthLayout';

export function AuthPage() {
    const auth = useAuthFlow();
    const navigate = useNavigate();
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [isPasswordVisible, setIsPasswordVisible] = useState(false);

    async function submitCredentials(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        if (await auth.login(email, password)) {
            setPassword('');
            navigate('/dashboard', { replace: true });
        }
    }

    return (
        <AuthLayout isLoading={auth.isPending} loadingMessage="Iniciando sesión…">
            <section className="auth-form-wrap" aria-labelledby="auth-title">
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
                    <div className="password-field">
                        <input
                            id="password"
                            name="password"
                            type={isPasswordVisible ? 'text' : 'password'}
                            autoComplete="current-password"
                            value={password}
                            onChange={(event) => setPassword(event.target.value)}
                            placeholder="Introduce tu contraseña"
                            required
                            disabled={auth.isPending}
                        />
                        <button
                            className="password-visibility-button"
                            type="button"
                            aria-label={`${isPasswordVisible ? 'Ocultar' : 'Mostrar'} contraseña de acceso`}
                            aria-pressed={isPasswordVisible}
                            onClick={() => setIsPasswordVisible(!isPasswordVisible)}
                            disabled={auth.isPending}
                        >
                            <svg aria-hidden="true" focusable="false" viewBox="0 0 24 24">
                                <path d="M2.5 12s3.2-6 9.5-6 9.5 6 9.5 6-3.2 6-9.5 6-9.5-6-9.5-6Z" />
                                <circle cx="12" cy="12" r="2.7" />
                                {!isPasswordVisible && <path d="m4 4 16 16" />}
                            </svg>
                        </button>
                    </div>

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
            </section>
        </AuthLayout>
    );
}