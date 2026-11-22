import { useState, type FormEvent } from 'react';
import type { CreateTimeEntryRequest, TrackingTask } from '../types/timeEntry';
import { TimeTrackingApiError } from '../services/timeTrackingApi';

interface TimeEntryFormProps {
    tasks: TrackingTask[];
    timeZoneId: string;
    maxLocalDateTime: string;
    initialStartDate?: string;
    disabled: boolean;
    onSubmit: (request: CreateTimeEntryRequest) => Promise<unknown>;
}

/** Collects a local time interval and eligible task for a new immutable entry. */
export function TimeEntryForm({
    tasks,
    timeZoneId,
    maxLocalDateTime,
    initialStartDate,
    disabled,
    onSubmit,
}: TimeEntryFormProps) {
    const [taskId, setTaskId] = useState('');
    const [startDate, setStartDate] = useState(initialStartDate ?? '');
    const [startTime, setStartTime] = useState('');
    const [endDate, setEndDate] = useState('');
    const [endTime, setEndTime] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [maxLocalDate, maxLocalTime] = maxLocalDateTime.split('T');

    async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        setError(null);
        setSuccess(false);
        setIsSubmitting(true);

        try {
            await onSubmit({
                taskId,
                startTime: `${startDate}T${startTime}`,
                endTime: `${endDate}T${endTime}`,
            });
            setStartDate('');
            setStartTime('');
            setEndDate('');
            setEndTime('');
            setSuccess(true);
        } catch (submitError: unknown) {
            setError(submitError instanceof TimeTrackingApiError || submitError instanceof Error
                ? submitError.message
                : 'No se pudo registrar la imputación.');
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <form className="time-tracking-form" onSubmit={event => void handleSubmit(event)}>
            <header className="time-tracking-form__header">
                <h2>Registrar tiempo</h2>
                <span>Zona horaria: {timeZoneId}</span>
            </header>
            <label className="time-tracking-form__field time-tracking-form__field--task">
                Tarea
                <select required value={taskId} onChange={event => setTaskId(event.target.value)} disabled={disabled}>
                    <option value="">Selecciona una tarea</option>
                    {tasks.map(task => (
                        <option key={task.id} value={task.id}>{task.title} · {task.status}</option>
                    ))}
                </select>
            </label>
            <fieldset className="time-tracking-form__interval">
                <legend>Inicio</legend>
                <label className="time-tracking-form__field">
                    Fecha
                    <input
                        aria-label="Fecha de inicio"
                        required
                        type="date"
                        max={maxLocalDate || undefined}
                        value={startDate}
                        onChange={event => setStartDate(event.target.value)}
                        disabled={disabled}
                    />
                </label>
                <label className="time-tracking-form__field">
                    Hora
                    <input
                        aria-label="Hora de inicio"
                        required
                        type="time"
                        max={startDate === maxLocalDate ? maxLocalTime || undefined : undefined}
                        value={startTime}
                        onChange={event => setStartTime(event.target.value)}
                        disabled={disabled}
                    />
                </label>
            </fieldset>
            <fieldset className="time-tracking-form__interval">
                <legend>Fin</legend>
                <label className="time-tracking-form__field">
                    Fecha
                    <input
                        aria-label="Fecha de fin"
                        required
                        type="date"
                        max={maxLocalDate || undefined}
                        value={endDate}
                        onChange={event => setEndDate(event.target.value)}
                        disabled={disabled}
                    />
                </label>
                <label className="time-tracking-form__field">
                    Hora
                    <input
                        aria-label="Hora de fin"
                        required
                        type="time"
                        max={endDate === maxLocalDate ? maxLocalTime || undefined : undefined}
                        value={endTime}
                        onChange={event => setEndTime(event.target.value)}
                        disabled={disabled}
                    />
                </label>
            </fieldset>
            {error && <p className="time-tracking-message time-tracking-message--error" role="alert">{error}</p>}
            {success && <p className="time-tracking-message" role="status">Imputación registrada.</p>}
            <button className="time-tracking-button" type="submit" disabled={disabled || isSubmitting || tasks.length === 0}>
                {isSubmitting ? 'Guardando…' : 'Registrar imputación'}
            </button>
        </form>
    );
}