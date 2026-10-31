import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useRegistrationFlow } from '../hooks/useRegistrationFlow';
import './RegistrationPage.css';

const PASSWORD_POLICY_PATTERN = '(?=.*[A-Z])(?=.*[a-z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}';

export function RegistrationPage() {
    const registration = useRegistrationFlow();
    const navigate = useNavigate();
    const [fullName, setFullName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');

    async function submitRegistration(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        const succeeded = await registration.submitRegistration({ fullName, email, password });

        if (succeeded) {
            setPassword('');
            navigate('/login', { replace: true });
        }
    }

    return (
        <main className="auth-shell registration-shell">
            <aside className="auth-rail" aria-label="Mycroft">
                <Link className="brand" to="/" aria-label="Mycroft, inicio">
                    <span className="brand-mark" aria-hidden="true">M</span>
                    <span>MYCROFT</span>
                </Link>

                <div className="rail-content">
                    <p className="eyebrow">IDENTIDAD / REGISTRO</p>
                    <h1>Tu espacio de trabajo empieza aquí.</h1>
                </div>

                <div className="rail-footer">
                    <span className="rail-seal" aria-hidden="true">M/</span>
                    <span>ESPACIO PERSONAL</span>
                </div>
            </aside>

            <section className="auth-content" aria-labelledby="registration-title">
                <div className="auth-content-top">
                    <span>MYCROFT <span className="top-divider">/</span> WORKSPACE</span>
                    <span className="connection-status"><span aria-hidden="true" /> ALTA PERSONAL</span>
                </div>

                <div className="auth-form-wrap registration-form-wrap">
                    <p className="eyebrow form-kicker">CREA TU CUENTA</p>
                    <h2 id="registration-title">Crear cuenta</h2>
                    <p className="form-intro">Completa tus datos para crear tu espacio personal de Mycroft.</p>

                    <form className="auth-form" onSubmit={(event) => void submitRegistration(event)}>
                        <label className="field-label" htmlFor="registration-full-name">Nombre completo</label>
                        <input
                            id="registration-full-name"
                            name="fullName"
                            type="text"
                            autoComplete="name"
                            maxLength={88}
                            value={fullName}
                            onChange={(event) => setFullName(event.target.value)}
                            placeholder="Tu nombre completo"
                            required
                            disabled={registration.isPending}
                        />

                        <label className="field-label registration-field-label" htmlFor="registration-email">
                            Correo electrónico
                        </label>
                        <input
                            id="registration-email"
                            name="email"
                            type="email"
                            autoComplete="email"
                            autoCapitalize="none"
                            spellCheck={false}
                            value={email}
                            onChange={(event) => setEmail(event.target.value)}
                            placeholder="nombre@correo.com"
                            required
                            disabled={registration.isPending}
                        />

                        <label className="field-label registration-field-label" htmlFor="registration-password">
                            Contraseña
                        </label>
                        <input
                            id="registration-password"
                            name="password"
                            type="password"
                            autoComplete="new-password"
                            minLength={8}
                            pattern={PASSWORD_POLICY_PATTERN}
                            title="Mínimo 8 caracteres, con mayúscula, minúscula, dígito y símbolo."
                            aria-describedby="registration-password-policy"
                            value={password}
                            onChange={(event) => setPassword(event.target.value)}
                            placeholder="Crea una contraseña"
                            required
                            disabled={registration.isPending}
                        />
                        <p className="registration-policy" id="registration-password-policy">
                            Mínimo 8 caracteres, con al menos una mayúscula, una minúscula, un dígito y un símbolo.
                        </p>

                        {registration.errorMessage && (
                            <p className="form-error" role="alert">{registration.errorMessage}</p>
                        )}

                        <button className="primary-button" type="submit" disabled={registration.isPending}>
                            {registration.isPending ? 'Creando cuenta…' : 'Crear cuenta'}
                            <span aria-hidden="true">→</span>
                        </button>
                    </form>

                    <div className="resend-row">
                        <span>¿Ya tienes una cuenta?</span>
                        <Link className="text-button" to="/login">Iniciar sesión</Link>
                    </div>
                </div>

                <footer className="auth-footer">
                    <span>MYCROFT · REGISTRO PERSONAL</span>
                    <span>01 / 01</span>
                </footer>
            </section>
        </main>
    );
}