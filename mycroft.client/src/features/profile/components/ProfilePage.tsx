import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useOwnProfile } from '../hooks/useOwnProfile';
import { ProfileApiError } from '../services/profileApi';
import './ProfilePage.css';

const MAX_FULL_NAME_LENGTH = 150;

function getLoadErrorMessage(statusCode: number | null): string {
    return statusCode === 401
        ? 'Tu sesión ya no es válida. Inicia sesión de nuevo para consultar tu perfil.'
        : 'No se pudo cargar tu perfil. Vuelve a intentarlo.';
}

export function ProfilePage() {
    const profile = useOwnProfile();
    const [fullName, setFullName] = useState('');
    const [saveError, setSaveError] = useState<string | null>(null);
    const [savedMessage, setSavedMessage] = useState<string | null>(null);

    useEffect(() => {
        if (profile.data !== null) {
            setFullName(profile.data.fullName);
        }
    }, [profile.data]);

    async function handleSubmit(event: React.FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        setSaveError(null);
        setSavedMessage(null);

        try {
            await profile.saveFullName(fullName);
            setSavedMessage('Cambios guardados.');
        } catch (error: unknown) {
            if (error instanceof ProfileApiError && error.statusCode === 400) {
                setSaveError('Escribe un nombre válido de hasta 150 caracteres.');
            } else if (error instanceof ProfileApiError && error.statusCode === 401) {
                setSaveError('Tu sesión ya no es válida. Inicia sesión de nuevo.');
            } else {
                setSaveError('No se pudo guardar el perfil. Vuelve a intentarlo.');
            }
        }
    }

    function handleCancel(): void {
        setFullName(profile.data?.fullName ?? '');
        setSaveError(null);
        setSavedMessage(null);
    }

    if (profile.isLoading) {
        return <section className="profile-page" aria-labelledby="profile-title">
            <p className="profile-page__eyebrow">CUENTA</p>
            <h1 id="profile-title">Perfil</h1>
            <p role="status">Cargando perfil…</p>
        </section>;
    }

    if (profile.error !== null || profile.data === null) {
        return <section className="profile-page" aria-labelledby="profile-title">
            <p className="profile-page__eyebrow">CUENTA</p>
            <h1 id="profile-title">Perfil</h1>
            <p className="profile-page__error" role="alert">
                {getLoadErrorMessage(profile.errorStatusCode)}
            </p>
            {profile.errorStatusCode === 401 ? (
                <Link className="profile-page__link" to="/login">Iniciar sesión</Link>
            ) : (
                <button className="profile-page__button profile-page__button--secondary" type="button" onClick={profile.retry}>
                    Reintentar
                </button>
            )}
        </section>;
    }

    const hasChanges = fullName !== profile.data.fullName;
    const isNameValid = fullName.trim().length > 0 && fullName.length <= MAX_FULL_NAME_LENGTH;

    return (
        <section className="profile-page" aria-labelledby="profile-title">
            <header className="profile-page__header">
                <div>
                    <p className="profile-page__eyebrow">CUENTA</p>
                    <h1 id="profile-title">Perfil</h1>
                </div>
                <span className="profile-page__initial" aria-hidden="true">
                    {profile.data.fullName.charAt(0).toUpperCase()}
                </span>
            </header>

            <form className="profile-form" onSubmit={handleSubmit}>
                <div className="profile-form__field">
                    <label htmlFor="profile-full-name">Nombre completo</label>
                    <input
                        id="profile-full-name"
                        name="fullName"
                        type="text"
                        value={fullName}
                        maxLength={MAX_FULL_NAME_LENGTH}
                        required
                        aria-invalid={saveError !== null}
                        aria-describedby={saveError !== null ? 'profile-name-error' : 'profile-name-hint'}
                        onChange={event => {
                            setFullName(event.target.value);
                            setSaveError(null);
                            setSavedMessage(null);
                        }}
                    />
                    {saveError !== null ? (
                        <span id="profile-name-error" className="profile-form__error" role="alert">{saveError}</span>
                    ) : (
                        <span id="profile-name-hint" className="profile-form__hint">Máximo 150 caracteres</span>
                    )}
                </div>

                <div className="profile-form__field">
                    <label htmlFor="profile-email">Correo electrónico</label>
                    <input id="profile-email" name="email" type="email" value={profile.data.email} readOnly />
                    <span className="profile-form__hint">El correo no se puede editar aquí</span>
                </div>

                <div className="profile-form__actions">
                    {hasChanges && (
                        <button
                            className="profile-page__button profile-page__button--secondary"
                            type="button"
                            disabled={profile.isSaving}
                            onClick={handleCancel}
                        >
                            Cancelar
                        </button>
                    )}
                    <button
                        className="profile-page__button"
                        type="submit"
                        disabled={!hasChanges || !isNameValid || profile.isSaving}
                    >
                        {profile.isSaving ? 'Guardando…' : 'Guardar cambios'}
                    </button>
                </div>
                {savedMessage !== null && <p className="profile-form__success" role="status">{savedMessage}</p>}
            </form>
        </section>
    );
}