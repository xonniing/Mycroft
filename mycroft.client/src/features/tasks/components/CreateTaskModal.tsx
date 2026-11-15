import { useRef, useState, type FormEvent, type KeyboardEvent } from 'react';
import { useCreateTask } from '../hooks/useCreateTask';
import { useProjects } from '../hooks/useProjects';
import { TasksApiError } from '../services/tasksApi';
import { TASK_STATUSES, type TaskStatus } from '../types/taskDto';

interface CreateTaskModalProps {
    onCancel: () => void;
    onCreated: () => void;
}

const SERVER_FIELD_NAMES: Record<string, string> = {
    title: 'title',
    description: 'description',
    estimatedhours: 'estimatedHours',
    projectid: 'projectId',
    status: 'status',
    reason: 'reason',
    duedate: 'dueDate',
};

const STATUS_LABELS: Record<TaskStatus, string> = {
    ToDo: 'Por hacer',
    InProgress: 'En curso',
    InReview: 'En revisión',
    Done: 'Completada',
    Blocked: 'Bloqueada',
};

export function CreateTaskModal({ onCancel, onCreated }: CreateTaskModalProps) {
    const dialogRef = useRef<HTMLElement>(null);
    const projectsQuery = useProjects();
    const createTask = useCreateTask();
    const [title, setTitle] = useState('');
    const [description, setDescription] = useState('');
    const [estimatedHours, setEstimatedHours] = useState('');
    const [projectId, setProjectId] = useState('');
    const [status, setStatus] = useState<TaskStatus | ''>('');
    const [reason, setReason] = useState('');
    const [dueDate, setDueDate] = useState('');
    const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
    const [formMessage, setFormMessage] = useState<string | null>(null);
    const projects = projectsQuery.data ?? [];
    const estimatedHoursValue = Number(estimatedHours);
    const isFormValid = title.trim().length > 0
        && description.trim().length > 0
        && Number.isInteger(estimatedHoursValue)
        && estimatedHoursValue > 0
        && projectId.length > 0
        && status !== ''
        && (status !== 'Blocked' || (reason.trim().length > 0 && reason.length <= 255));

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setFieldErrors({});
        setFormMessage(null);

        const hours = Number(estimatedHours);
        const validationErrors: Record<string, string> = {};
        if (title.trim().length === 0) validationErrors.title = 'El título es obligatorio.';
        if (description.trim().length === 0) validationErrors.description = 'La descripción es obligatoria.';
        if (!Number.isInteger(hours) || hours <= 0) {
            validationErrors.estimatedHours = 'Introduce un número entero mayor que cero.';
        }
        if (projectId.length === 0) validationErrors.projectId = 'Selecciona un proyecto.';
        if (status === '') validationErrors.status = 'Selecciona un estado.';
        if (status === 'Blocked') {
            if (reason.trim().length === 0) {
                validationErrors.reason = 'El motivo del bloqueo es obligatorio.';
            } else if (reason.length > 255) {
                validationErrors.reason = 'El motivo no puede superar los 255 caracteres.';
            }
        }

        if (Object.keys(validationErrors).length > 0) {
            setFieldErrors(validationErrors);
            return;
        }

        if (status === '') return;

        try {
            await createTask.mutateAsync({
                title: title.trim(),
                description: description.trim(),
                estimatedHours: hours,
                projectId,
                status,
                reason: status === 'Blocked' ? reason.trim() : null,
                dueDate: dueDate === '' ? null : `${dueDate}T00:00:00`,
            });
            onCreated();
        } catch (error: unknown) {
            if (error instanceof TasksApiError && error.statusCode === 400) {
                const serverErrors: Record<string, string> = {};
                for (const [field, messages] of Object.entries(error.validationErrors ?? {})) {
                    const mappedField = SERVER_FIELD_NAMES[field.toLowerCase()];
                    if (mappedField !== undefined && messages.length > 0) {
                        serverErrors[mappedField] = messages[0];
                    }
                }
                setFieldErrors(serverErrors);
                setFormMessage(Object.keys(serverErrors).length === 0
                    ? 'Revisa los datos e inténtalo de nuevo.'
                    : null);
                return;
            }

            if (error instanceof TasksApiError && error.statusCode === 401) {
                setFormMessage('Tu sesión ya no está disponible. Inicia sesión e inténtalo de nuevo.');
                return;
            }

            if (error instanceof TasksApiError && error.statusCode === 404) {
                setFormMessage('El proyecto seleccionado ya no está disponible. Elige otro proyecto.');
                return;
            }

            setFormMessage('No se pudo crear la tarea. Revisa tu conexión e inténtalo de nuevo.');
        }
    }

    function handleDialogKeyDown(event: KeyboardEvent<HTMLElement>) {
        if (event.key === 'Escape') {
            event.preventDefault();
            onCancel();
            return;
        }

        if (event.key !== 'Tab') return;
        const focusableElements = dialogRef.current?.querySelectorAll<HTMLElement>(
            'button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled])',
        );
        if (focusableElements === undefined || focusableElements.length === 0) return;

        const firstElement = focusableElements[0];
        const lastElement = focusableElements[focusableElements.length - 1];
        if (event.shiftKey && document.activeElement === firstElement) {
            event.preventDefault();
            lastElement.focus();
        } else if (!event.shiftKey && document.activeElement === lastElement) {
            event.preventDefault();
            firstElement.focus();
        }
    }

    return (
        <div className="quick-create-overlay">
            <section
                ref={dialogRef}
                className="quick-create-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby="quick-create-title"
                onKeyDown={handleDialogKeyDown}
            >
                <header className="quick-create-modal__header">
                    <div>
                        <p className="quick-create-modal__eyebrow">TAREAS</p>
                        <h2 id="quick-create-title">Nueva tarea</h2>
                    </div>
                    <button
                        className="quick-create-modal__close"
                        type="button"
                        aria-label="Cancelar creación de tarea"
                        onClick={onCancel}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </header>

                <form className="quick-create-form" noValidate onSubmit={handleSubmit}>
                    <label className="quick-create-form__required" htmlFor="quick-create-title-input">
                        Título
                    </label>
                    <input
                        id="quick-create-title-input"
                        autoFocus
                        autoComplete="off"
                        value={title}
                        aria-invalid={fieldErrors.title !== undefined}
                        aria-describedby={fieldErrors.title ? 'quick-create-title-error' : undefined}
                        onChange={event => setTitle(event.target.value)}
                    />
                    {fieldErrors.title && <p id="quick-create-title-error" className="quick-create-field-error">{fieldErrors.title}</p>}

                    <label className="quick-create-form__required" htmlFor="quick-create-description">
                        Descripción
                    </label>
                    <textarea
                        id="quick-create-description"
                        rows={4}
                        value={description}
                        aria-invalid={fieldErrors.description !== undefined}
                        aria-describedby={fieldErrors.description ? 'quick-create-description-error' : undefined}
                        onChange={event => setDescription(event.target.value)}
                    />
                    {fieldErrors.description && <p id="quick-create-description-error" className="quick-create-field-error">{fieldErrors.description}</p>}

                    <label className="quick-create-form__required" htmlFor="quick-create-hours">
                        Horas estimadas
                    </label>
                    <input
                        id="quick-create-hours"
                        type="number"
                        min="1"
                        step="1"
                        inputMode="numeric"
                        value={estimatedHours}
                        aria-invalid={fieldErrors.estimatedHours !== undefined}
                        aria-describedby={fieldErrors.estimatedHours ? 'quick-create-hours-error' : undefined}
                        onChange={event => setEstimatedHours(event.target.value)}
                    />
                    {fieldErrors.estimatedHours && <p id="quick-create-hours-error" className="quick-create-field-error">{fieldErrors.estimatedHours}</p>}

                    <label htmlFor="quick-create-due-date">Fecha de vencimiento</label>
                    <input
                        id="quick-create-due-date"
                        type="date"
                        value={dueDate}
                        aria-invalid={fieldErrors.dueDate !== undefined}
                        aria-describedby={fieldErrors.dueDate ? 'quick-create-due-date-error' : undefined}
                        onChange={event => setDueDate(event.target.value)}
                    />
                    {fieldErrors.dueDate && <p id="quick-create-due-date-error" className="quick-create-field-error">{fieldErrors.dueDate}</p>}

                    <label className="quick-create-form__required" htmlFor="quick-create-status">
                        Estado
                    </label>
                    <select
                        id="quick-create-status"
                        value={status}
                        required
                        aria-required="true"
                        aria-invalid={fieldErrors.status !== undefined}
                        aria-describedby={fieldErrors.status ? 'quick-create-status-error' : undefined}
                        onChange={event => setStatus(event.target.value as TaskStatus | '')}
                    >
                        <option value="">Selecciona un estado</option>
                        {TASK_STATUSES.map(taskStatus => (
                            <option key={taskStatus} value={taskStatus}>{STATUS_LABELS[taskStatus]}</option>
                        ))}
                    </select>
                    {fieldErrors.status && <p id="quick-create-status-error" className="quick-create-field-error">{fieldErrors.status}</p>}

                    {status === 'Blocked' && (
                        <>
                            <label className="quick-create-form__required" htmlFor="quick-create-reason">
                                Motivo del bloqueo
                            </label>
                            <textarea
                                id="quick-create-reason"
                                rows={3}
                                maxLength={255}
                                value={reason}
                                aria-invalid={fieldErrors.reason !== undefined}
                                aria-describedby={fieldErrors.reason ? 'quick-create-reason-error' : 'quick-create-reason-hint'}
                                onChange={event => setReason(event.target.value)}
                            />
                            {fieldErrors.reason
                                ? <p id="quick-create-reason-error" className="quick-create-field-error">{fieldErrors.reason}</p>
                                : <p id="quick-create-reason-hint" className="quick-create-form__notice">Máximo 255 caracteres.</p>}
                        </>
                    )}

                    <label className="quick-create-form__required" htmlFor="quick-create-project">
                        Proyecto
                    </label>
                    <select
                        id="quick-create-project"
                        value={projectId}
                        required
                        disabled={projects.length === 0 || projectsQuery.isPending || projectsQuery.isError}
                        aria-required="true"
                        aria-invalid={fieldErrors.projectId !== undefined}
                        aria-describedby={fieldErrors.projectId ? 'quick-create-project-error' : undefined}
                        onChange={event => setProjectId(event.target.value)}
                    >
                        <option value="">Selecciona un proyecto</option>
                        {projects.map(project => (
                            <option key={project.id} value={project.id}>{project.name}</option>
                        ))}
                    </select>
                    {fieldErrors.projectId && <p id="quick-create-project-error" className="quick-create-field-error">{fieldErrors.projectId}</p>}

                    {projectsQuery.isPending && <p role="status">Cargando proyectos…</p>}
                    {projectsQuery.isError && (
                        <div className="quick-create-form__notice" role="alert">
                            <span>No se pudieron cargar los proyectos.</span>
                            <button type="button" onClick={() => void projectsQuery.refetch()}>Reintentar</button>
                        </div>
                    )}
                    {!projectsQuery.isPending && !projectsQuery.isError && projects.length === 0 && (
                        <p className="quick-create-form__notice" role="status">No hay proyectos disponibles.</p>
                    )}
                    {formMessage && <p className="quick-create-form__error" role="alert">{formMessage}</p>}

                    <footer className="quick-create-form__actions">
                        <button className="quick-create-form__cancel" type="button" onClick={onCancel}>
                            Cancelar
                        </button>
                        <button
                            className="quick-create-form__submit"
                            type="submit"
                            disabled={!isFormValid
                                || createTask.isPending
                                || projects.length === 0
                                || projectsQuery.isPending
                                || projectsQuery.isError}
                        >
                            {createTask.isPending ? 'Guardando…' : 'Crear tarea'}
                        </button>
                    </footer>
                </form>
            </section>
        </div>
    );
}