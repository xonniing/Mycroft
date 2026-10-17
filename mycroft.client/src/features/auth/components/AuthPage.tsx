import { useState, type FormEvent } from 'react';
import { useAuthFlow } from '../hooks/useAuthFlow';

export function AuthPage() {
    const auth = useAuthFlow();
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [otpCode, setOtpCode] = useState('');

    async function submitCredentials(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        if (await auth.login(email, password)) {
            setPassword('');
        }
    }

    async function submitOtp(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        if (await auth.verifyOtp(otpCode)) {
            setOtpCode('');
        }
    }

    async function resendOtp(): Promise<void> {
        if (await auth.resendOtp()) {
            setOtpCode('');
        }
    }

    function startAnotherSession(): void {
        auth.reset();
        setOtpCode('');
    }

    const isOtpStage = auth.stage === 'otp';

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
                    <div className="auth-progress" aria-label={isOtpStage ? 'Paso 2 de 2' : 'Paso 1 de 2'}>
                        <span className={auth.stage === 'credentials' ? 'progress-step is-active' : 'progress-step is-complete'}>
                            <span className="progress-index">01</span>
                            <span>Credenciales</span>
                        </span>
                        <span className={isOtpStage || auth.stage === 'authenticated' ? 'progress-step is-active' : 'progress-step'}>
                            <span className="progress-index">02</span>
                            <span>Verificación</span>
                        </span>
                    </div>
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

                {auth.stage === 'credentials' && (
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
                    </div>
                )}

                {auth.stage === 'otp' && (
                    <div className="auth-form-wrap">
                        <p className="eyebrow form-kicker">VERIFICACIÓN / 02</p>
                        <h2 id="auth-title">Confirma tu acceso</h2>
                        <p className="form-intro">Introduce el código de seis dígitos enviado a <strong>{email}</strong>.</p>

                        <form className="auth-form" onSubmit={(event) => void submitOtp(event)}>
                            <label className="field-label" htmlFor="otp-code">Código de verificación</label>
                            <input
                                className="otp-input"
                                id="otp-code"
                                name="otp-code"
                                type="text"
                                inputMode="numeric"
                                autoComplete="one-time-code"
                                pattern="[0-9]{6}"
                                maxLength={6}
                                value={otpCode}
                                onChange={(event) => setOtpCode(event.target.value.replace(/[^0-9]/g, '').slice(0, 6))}
                                placeholder="000000"
                                aria-describedby="otp-hint"
                                required
                                autoFocus
                                disabled={auth.isPending}
                            />
                            <p className="field-hint" id="otp-hint">El código vence a los 15 minutos.</p>

                            {auth.errorMessage && <p className="form-error" role="alert">{auth.errorMessage}</p>}

                            <button className="primary-button" type="submit" disabled={auth.isPending || otpCode.length !== 6}>
                                {auth.isPending ? 'Verificando…' : 'Verificar código'}
                                <span aria-hidden="true">→</span>
                            </button>
                        </form>

                        <div className="resend-row">
                            <span>¿No recibiste el código?</span>
                            <button
                                className="text-button"
                                type="button"
                                onClick={() => void resendOtp()}
                                disabled={auth.isPending || auth.resendInSeconds > 0}
                            >
                                {auth.resendInSeconds > 0 ? `Reenviar en ${auth.resendInSeconds} s` : 'Reenviar código'}
                            </button>
                        </div>
                    </div>
                )}

                {auth.stage === 'authenticated' && auth.accessToken && (
                    <div className="auth-form-wrap success-state" aria-live="polite">
                        <span className="success-mark" aria-hidden="true">✓</span>
                        <p className="eyebrow form-kicker">VERIFICACIÓN COMPLETA</p>
                        <h2 id="auth-title">Sesión iniciada</h2>
                        <p className="form-intro">Tu identidad se ha confirmado correctamente.</p>
                        <button className="secondary-button" type="button" onClick={startAnotherSession}>
                            Iniciar otra sesión
                        </button>
                    </div>
                )}

                <footer className="auth-footer">
                    <span>MYCROFT · ACCESO CORPORATIVO</span>
                    <span>01 / 02</span>
                </footer>
            </section>
        </main>
    );
}