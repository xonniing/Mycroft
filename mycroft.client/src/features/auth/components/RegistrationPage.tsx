import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useRegistrationFlow } from '../hooks/useRegistrationFlow';
import { AuthLayout } from './AuthLayout';
import './RegistrationPage.css';

const PASSWORD_POLICY_PATTERN = '(?=.*[A-Z])(?=.*[a-z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}';
const REGISTRATION_TOAST_MESSAGE = 'Registro completado';

export function RegistrationPage() {
    const registration = useRegistrationFlow();
    const navigate = useNavigate();
    const [fullName, setFullName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');
    const [isPasswordVisible, setIsPasswordVisible] = useState(false);
    const [isConfirmationVisible, setIsConfirmationVisible] = useState(false);
    const passwordsDoNotMatch = confirmPassword.length > 0 && password !== confirmPassword;
    const isRegistrationLocked = registration.isPending || registration.isAutoLoginFailed;

    async function submitRegistration(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        if (passwordsDoNotMatch || registration.isAutoLoginFailed) {
            return;
        }

        const succeeded = await registration.submitRegistration({ fullName, email, password });

        if (succeeded) {
            navigate('/dashboard', {
                replace: true,
                state: { toastMessage: REGISTRATION_TOAST_MESSAGE },
            });
        }
    }

    return (
        <AuthLayout
            isLoading={registration.isPending}
            loadingMessage={registration.pendingStage === 'autoLogin' ? 'Iniciando sesión…' : 'Creando cuenta…'}
        >
            <section className="auth-form-wrap registration-form-wrap" aria-labelledby="registration-title">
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
                        disabled={isRegistrationLocked}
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
                        maxLength={150}
                        spellCheck={false}
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
                        placeholder="nombre@correo.com"
                        required
                        disabled={isRegistrationLocked}
                    />

                    <label className="field-label registration-field-label" htmlFor="registration-password">
                        Contraseña
                    </label>
                    <div className="password-field">
                        <input
                            id="registration-password"
                            name="password"
                            type={isPasswordVisible ? 'text' : 'password'}
                            autoComplete="new-password"
                            minLength={8}
                            pattern={PASSWORD_POLICY_PATTERN}
                            title="Mínimo 8 caracteres, con mayúscula, minúscula, dígito y símbolo."
                            aria-describedby="registration-password-policy"
                            value={password}
                            onChange={(event) => setPassword(event.target.value)}
                            placeholder="Crea una contraseña"
                            required
                            disabled={isRegistrationLocked}
                        />
                        <button
                            className="password-visibility-button"
                            type="button"
                            aria-label={`${isPasswordVisible ? 'Ocultar' : 'Mostrar'} contraseña de registro`}
                            aria-pressed={isPasswordVisible}
                            onClick={() => setIsPasswordVisible(!isPasswordVisible)}
                            disabled={isRegistrationLocked}
                        >
                            <svg aria-hidden="true" focusable="false" viewBox="0 0 24 24">
                                <path d="M2.5 12s3.2-6 9.5-6 9.5 6 9.5 6-3.2 6-9.5 6-9.5-6-9.5-6Z" />
                                <circle cx="12" cy="12" r="2.7" />
                                {!isPasswordVisible && <path d="m4 4 16 16" />}
                            </svg>
                        </button>
                    </div>
                    <p className="registration-policy" id="registration-password-policy">
                        Mínimo 8 caracteres, con al menos una mayúscula, una minúscula, un dígito y un símbolo.
                    </p>

                    <label className="field-label registration-field-label" htmlFor="registration-confirm-password">
                        Confirmar contraseña
                    </label>
                    <div className="password-field">
                        <input
                            id="registration-confirm-password"
                            name="confirmPassword"
                            type={isConfirmationVisible ? 'text' : 'password'}
                            autoComplete="new-password"
                            value={confirmPassword}
                            onChange={(event) => setConfirmPassword(event.target.value)}
                            placeholder="Repite tu contraseña"
                            required
                            aria-invalid={passwordsDoNotMatch}
                            aria-describedby={passwordsDoNotMatch ? 'registration-confirm-password-error' : undefined}
                            disabled={isRegistrationLocked}
                        />
                        <button
                            className="password-visibility-button"
                            type="button"
                            aria-label={`${isConfirmationVisible ? 'Ocultar' : 'Mostrar'} confirmación de contraseña`}
                            aria-pressed={isConfirmationVisible}
                            onClick={() => setIsConfirmationVisible(!isConfirmationVisible)}
                            disabled={registration.isPending}
                        >
                            <svg aria-hidden="true" focusable="false" viewBox="0 0 24 24">
                                <path d="M2.5 12s3.2-6 9.5-6 9.5 6 9.5 6-3.2 6-9.5 6-9.5-6-9.5-6Z" />
                                <circle cx="12" cy="12" r="2.7" />
                                {!isConfirmationVisible && <path d="m4 4 16 16" />}
                            </svg>
                        </button>
                    </div>
                    {passwordsDoNotMatch && (
                        <p className="form-error" id="registration-confirm-password-error" role="alert">
                            Las contraseñas no coinciden
                        </p>
                    )}

                    {registration.errorMessage && (
                        <p className="form-error" role="alert">{registration.errorMessage}</p>
                    )}
                    {registration.isAutoLoginFailed && (
                        <Link className="text-button" to="/login">Ir a iniciar sesión</Link>
                    )}

                    <button
                        className="primary-button"
                        type="submit"
                        disabled={isRegistrationLocked || passwordsDoNotMatch}
                    >
                        {registration.isPending ? 'Procesando…' : 'Crear cuenta'}
                        <span aria-hidden="true">→</span>
                    </button>
                </form>

                <div className="resend-row">
                    <span>¿Ya tienes una cuenta?</span>
                    <Link className="text-button" to="/login">Iniciar sesión</Link>
                </div>
            </section>
        </AuthLayout>
    );
}