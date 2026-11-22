import { useState, type FormEvent } from 'react';
import type { AbsenceType, CreateUserAbsenceRequest } from '../types/timeEntry';
import { TimeTrackingApiError } from '../services/timeTrackingApi';

interface UserAbsenceFormProps {
    disabled: boolean;
    onSubmit: (request: CreateUserAbsenceRequest) => Promise<unknown>;
}

/** Collects an inclusive vacation or sick-leave date range. */
export function UserAbsenceForm({ disabled, onSubmit }: UserAbsenceFormProps) {
    const [startDate, setStartDate] = useState('');
    const [endDate, setEndDate] = useState('');
    const [absenceType, setAbsenceType] = useState<AbsenceType>('Vacation');
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        setError(null);
        setSuccess(false);
        setIsSubmitting(true);

        try {
            await onSubmit({ startDate, endDate, absenceType });
            setStartDate('');
            setEndDate('');
            setSuccess(true);
        } catch (submitError: unknown) {
            setError(submitError instanceof TimeTrackingApiError || submitError instanceof Error
                ? submitError.message
                : 'No se pudo registrar la ausencia.');
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <form className="time-tracking-form time-tracking-form--absence" onSubmit={event => void handleSubmit(event)}>
            <header className="time-tracking-form__header">
                <h2>Registrar ausencia</h2>
                <span>Rango inclusivo</span>
            </header>
            <label className="time-tracking-form__field">
                Tipo
                <select
                    value={absenceType}
                    onChange={event => setAbsenceType(event.target.value as AbsenceType)}
                    disabled={disabled}
                >
                    <option value="Vacation">Vacaciones</option>
                    <option value="SickLeave">Baja médica</option>
                </select>
            </label>
            <label className="time-tracking-form__field">
                Desde
                <input required type="date" value={startDate} onChange={event => setStartDate(event.target.value)} disabled={disabled} />
            </label>
            <label className="time-tracking-form__field">
                Hasta
                <input required type="date" min={startDate || undefined} value={endDate} onChange={event => setEndDate(event.target.value)} disabled={disabled} />
            </label>
            {error && <p className="time-tracking-message time-tracking-message--error" role="alert">{error}</p>}
            {success && <p className="time-tracking-message" role="status">Ausencia registrada.</p>}
            <button className="time-tracking-button time-tracking-button--secondary" type="submit" disabled={disabled || isSubmitting}>
                {isSubmitting ? 'Guardando…' : 'Guardar ausencia'}
            </button>
        </form>
    );
}