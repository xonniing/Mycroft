import { useEffect, useRef, useState, type FormEvent, type KeyboardEvent, type MouseEvent } from 'react';
import { useProjects } from '../hooks/useProjects';
import { useTaskForEdit } from '../hooks/useTaskForEdit';
import { useUpdateTask } from '../hooks/useUpdateTask';
import { TasksApiError } from '../services/tasksApi';
import { TASK_STATUSES, type TaskForEditResponse, type TaskStatus } from '../types/taskDto';
import './TaskEditModal.css';

interface TaskEditModalProps {
    taskId: string;
    onClose: () => void;
}

const ARCHIVED_PROJECT_MESSAGE = 'Este proyecto está archivado y no admite modificaciones';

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

/** Edits a task using its current server values and the create form's validation rules. */
export function TaskEditModal({ taskId, onClose }: TaskEditModalProps) {
    const dialogRef = useRef<HTMLElement>(null);
    const taskQuery = useTaskForEdit(taskId);
    const updateTask = useUpdateTask();
    const projectsQuery = useProjects();
    const [title, setTitle] = useState('');
    const [description, setDescription] = useState('');
    const [estimatedHours, setEstimatedHours] = useState('');
    const [projectId, setProjectId] = useState('');
    const [status, setStatus] = useState<TaskStatus | ''>('');
    const [reason, setReason] = useState('');
    const [dueDate, setDueDate] = useState('');
    const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
    const [formMessage, setFormMessage] = useState<string | null>(null);
    const [canReload, setCanReload] = useState(false);
    const task = taskQuery.data;
    const projects = projectsQuery.data ?? [];
    const estimatedHoursValue = Number(estimatedHours);
    const isFormValid = title.trim().length > 0
        && description.trim().length > 0
        && Number.isInteger(estimatedHoursValue)
        && estimatedHoursValue > 0
        && projectId.length > 0
        && status !== ''
        && (status !== 'Blocked' || (reason.trim().length > 0 && reason.length <= 255));

    useEffect(() => {
        if (task === undefined) return;

        setTitle(task.title);
        setDescription(task.description ?? '');
        setEstimatedHours(String(task.estimatedHours));
        setProjectId(task.projectId);
        setStatus(task.status);
        setReason(task.reason ?? '');
        setDueDate(getDateInputValue(task.dueDate));
        setFieldErrors({});
        setFormMessage(null);
        setCanReload(false);
    }, [task]);

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setFieldErrors({});
        setFormMessage(null);
        setCanReload(false);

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

        if (task === undefined || status === '') return;

        const normalizedTitle = title.trim();
        const normalizedDescription = description.trim();
        const normalizedReason = status === 'Blocked' ? reason.trim() : null;
        if (isTaskUnchanged(task, normalizedTitle, normalizedDescription, hours, projectId, status, normalizedReason, dueDate)) {
            onClose();
            return;
        }

        try {
            await updateTask.mutateAsync({
                taskId,
                request: {
                    title: normalizedTitle,
                    description: normalizedDescription,
                    estimatedHours: hours,
                    projectId,
                    status,
                    reason: normalizedReason,
                    dueDate: getUpdatedDueDate(task, dueDate),
                    expectedUpdatedAt: task.updatedAt,
                },
            });
            onClose();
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
                setFormMessage('La tarea o el proyecto seleccionado ya no están disponibles. Los cambios no se han guardado.');
                return;
            }

            if (error instanceof TasksApiError && error.statusCode === 403) {
                setFormMessage('No tienes permiso para cambiar la fecha de vencimiento de esta tarea.');
                return;
            }

            if (error instanceof TasksApiError && error.statusCode === 409) {
                if (error.message === ARCHIVED_PROJECT_MESSAGE) {
                    setFormMessage(ARCHIVED_PROJECT_MESSAGE);
                    return;
                }

                setFormMessage('La tarea cambió desde que abriste el formulario. Recarga los valores actuales antes de guardar.');
                setCanReload(true);
                return;
            }

            setFormMessage('No se pudo actualizar la tarea. Revisa tu conexión e inténtalo de nuevo.');
        }
    }

    async function reloadCurrentValues(): Promise<void> {
        setCanReload(false);
        setFormMessage(null);
        const result = await taskQuery.refetch();
        if (result.isError || result.data === undefined) {
            setFormMessage('No se pudieron cargar los valores actuales de la tarea.');
            setCanReload(true);
            return;
        }

        setTitle(result.data.title);
        setDescription(result.data.description ?? '');
        setEstimatedHours(String(result.data.estimatedHours));
        setProjectId(result.data.projectId);
        setStatus(result.data.status);
        setReason(result.data.reason ?? '');
        setDueDate(getDateInputValue(result.data.dueDate));
        setFieldErrors({});
        setFormMessage(null);
    }

    function handleKeyDown(event: KeyboardEvent<HTMLElement>): void {
        if (event.key === 'Escape') {
            event.preventDefault();
            if (!updateTask.isPending) onClose();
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

    function handleOverlayMouseDown(event: MouseEvent<HTMLDivElement>): void {
        if (event.target === event.currentTarget && !updateTask.isPending) {
            onClose();
        }
    }

    return (
        <div
            className="task-edit-overlay"
            onMouseDown={handleOverlayMouseDown}
        >
            <section
                ref={dialogRef}
                className="task-edit-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby="task-edit-title"
                onKeyDown={handleKeyDown}
            >
                <header className="task-edit-modal__header">
                    <div>
                        <p className="task-edit-modal__eyebrow">TAREAS</p>
                        <h2 id="task-edit-title">Editar tarea</h2>
                    </div>
                    <button
                        className="task-edit-modal__close"
                        type="button"
                        aria-label="Cerrar modal de edición"
                        disabled={updateTask.isPending}
                        onClick={onClose}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </header>
                {taskQuery.isPending && (
                    <p className="task-edit-form__notice" role="status">Cargando tarea…</p>
                )}
                {!taskQuery.isPending && task === undefined && (
                    <div className="task-edit-form__notice" role="alert">
                        <span>{getLoadErrorMessage(taskQuery.error)}</span>
                        <button type="button" disabled={taskQuery.isFetching} onClick={() => void taskQuery.refetch()}>
                            Reintentar
                        </button>
                    </div>
                )}
                {task !== undefined && (
                    <>
                        {taskQuery.isError && (
                            <p className="task-edit-form__error" role="alert">
                                No se pudieron actualizar los valores actuales. Se conservan los cambios introducidos.
                            </p>
                        )}
                        <form className="task-edit-form" noValidate onSubmit={handleSubmit}>
                            <label className="task-edit-form__required" htmlFor="task-edit-title-input">Título</label>
                            <input
                                id="task-edit-title-input"
                                autoFocus
                                autoComplete="off"
                                value={title}
                                aria-invalid={fieldErrors.title !== undefined}
                                aria-describedby={fieldErrors.title ? 'task-edit-title-error' : undefined}
                                onChange={event => setTitle(event.target.value)}
                            />
                            {fieldErrors.title && <p id="task-edit-title-error" className="task-edit-field-error">{fieldErrors.title}</p>}

                            <label className="task-edit-form__required" htmlFor="task-edit-description">Descripción</label>
                            <textarea
                                id="task-edit-description"
                                rows={4}
                                value={description}
                                aria-invalid={fieldErrors.description !== undefined}
                                aria-describedby={fieldErrors.description ? 'task-edit-description-error' : undefined}
                                onChange={event => setDescription(event.target.value)}
                            />
                            {fieldErrors.description && <p id="task-edit-description-error" className="task-edit-field-error">{fieldErrors.description}</p>}

                            <label className="task-edit-form__required" htmlFor="task-edit-hours">Horas estimadas</label>
                            <input
                                id="task-edit-hours"
                                type="number"
                                min="1"
                                step="1"
                                inputMode="numeric"
                                value={estimatedHours}
                                aria-invalid={fieldErrors.estimatedHours !== undefined}
                                aria-describedby={fieldErrors.estimatedHours ? 'task-edit-hours-error' : undefined}
                                onChange={event => setEstimatedHours(event.target.value)}
                            />
                            {fieldErrors.estimatedHours && <p id="task-edit-hours-error" className="task-edit-field-error">{fieldErrors.estimatedHours}</p>}

                            <label htmlFor="task-edit-due-date">Fecha de vencimiento</label>
                            <input
                                id="task-edit-due-date"
                                type="date"
                                value={dueDate}
                                disabled={!task.canEditDueDate}
                                aria-invalid={fieldErrors.dueDate !== undefined}
                                aria-describedby={fieldErrors.dueDate
                                    ? 'task-edit-due-date-error'
                                    : !task.canEditDueDate ? 'task-edit-due-date-hint' : undefined}
                                onChange={event => setDueDate(event.target.value)}
                            />
                            {fieldErrors.dueDate && <p id="task-edit-due-date-error" className="task-edit-field-error">{fieldErrors.dueDate}</p>}
                            {!task.canEditDueDate && (
                                <p id="task-edit-due-date-hint" className="task-edit-form__hint">
                                    Solo la persona asignada o una persona Manager puede modificar el vencimiento.
                                </p>
                            )}

                            <label className="task-edit-form__required" htmlFor="task-edit-status">Estado</label>
                            <select
                                id="task-edit-status"
                                value={status}
                                required
                                aria-required="true"
                                aria-invalid={fieldErrors.status !== undefined}
                                aria-describedby={fieldErrors.status ? 'task-edit-status-error' : undefined}
                                onChange={event => setStatus(event.target.value as TaskStatus | '')}
                            >
                                <option value="">Selecciona un estado</option>
                                {TASK_STATUSES.map(taskStatus => (
                                    <option key={taskStatus} value={taskStatus}>{STATUS_LABELS[taskStatus]}</option>
                                ))}
                            </select>
                            {fieldErrors.status && <p id="task-edit-status-error" className="task-edit-field-error">{fieldErrors.status}</p>}

                            {status === 'Blocked' && (
                                <>
                                    <label className="task-edit-form__required" htmlFor="task-edit-reason">Motivo del bloqueo</label>
                                    <textarea
                                        id="task-edit-reason"
                                        rows={3}
                                        maxLength={255}
                                        value={reason}
                                        aria-invalid={fieldErrors.reason !== undefined}
                                        aria-describedby={fieldErrors.reason ? 'task-edit-reason-error' : 'task-edit-reason-hint'}
                                        onChange={event => setReason(event.target.value)}
                                    />
                                    {fieldErrors.reason
                                        ? <p id="task-edit-reason-error" className="task-edit-field-error">{fieldErrors.reason}</p>
                                        : <p id="task-edit-reason-hint" className="task-edit-form__hint">Máximo 255 caracteres.</p>}
                                </>
                            )}

                            <label className="task-edit-form__required" htmlFor="task-edit-project">Proyecto</label>
                            <select
                                id="task-edit-project"
                                value={projectId}
                                required
                                disabled={projects.length === 0 || projectsQuery.isPending || projectsQuery.isError}
                                aria-required="true"
                                aria-invalid={fieldErrors.projectId !== undefined}
                                aria-describedby={fieldErrors.projectId ? 'task-edit-project-error' : undefined}
                                onChange={event => setProjectId(event.target.value)}
                            >
                                <option value="">Selecciona un proyecto</option>
                                {projects.map(project => (
                                    <option key={project.id} value={project.id}>{project.name}</option>
                                ))}
                            </select>
                            {fieldErrors.projectId && <p id="task-edit-project-error" className="task-edit-field-error">{fieldErrors.projectId}</p>}

                            {projectsQuery.isPending && <p className="task-edit-form__hint" role="status">Cargando proyectos…</p>}
                            {projectsQuery.isError && (
                                <div className="task-edit-form__notice" role="alert">
                                    <span>No se pudieron cargar los proyectos.</span>
                                    <button type="button" onClick={() => void projectsQuery.refetch()}>Reintentar</button>
                                </div>
                            )}
                            {!projectsQuery.isPending && !projectsQuery.isError && projects.length === 0 && (
                                <p className="task-edit-form__hint" role="status">No hay proyectos disponibles.</p>
                            )}
                            {formMessage && <p className="task-edit-form__error" role="alert">{formMessage}</p>}
                            {canReload && (
                                <button
                                    className="task-edit-form__reload"
                                    type="button"
                                    disabled={taskQuery.isFetching || updateTask.isPending}
                                    onClick={() => void reloadCurrentValues()}
                                >
                                    Recargar valores actuales
                                </button>
                            )}

                            <footer className="task-edit-form__actions">
                                <button
                                    className="task-edit-form__cancel"
                                    type="button"
                                    disabled={updateTask.isPending}
                                    onClick={onClose}
                                >
                                    Cancelar
                                </button>
                                <button
                                    className="task-edit-form__submit"
                                    type="submit"
                                    disabled={!isFormValid
                                        || updateTask.isPending
                                        || projects.length === 0
                                        || projectsQuery.isPending
                                        || projectsQuery.isError
                                        || taskQuery.isFetching}
                                >
                                    {updateTask.isPending ? 'Guardando…' : 'Guardar cambios'}
                                </button>
                            </footer>
                        </form>
                    </>
                )}
            </section>
        </div>
    );
}

function isTaskUnchanged(
    task: TaskForEditResponse,
    title: string,
    description: string,
    estimatedHours: number,
    projectId: string,
    status: TaskStatus,
    reason: string | null,
    dueDate: string,
): boolean {
    return title === task.title.trim()
        && description === (task.description ?? '').trim()
        && estimatedHours === task.estimatedHours
        && projectId === task.projectId
        && status === task.status
        && (!task.canEditDueDate || dueDate === getDateInputValue(task.dueDate))
        && (status !== 'Blocked' || reason === (task.reason ?? '').trim());
}

function getDateInputValue(dueDate: string | null): string {
    return dueDate?.slice(0, 10) ?? '';
}

function getUpdatedDueDate(task: TaskForEditResponse, dueDate: string): string | null {
    if (!task.canEditDueDate || dueDate === getDateInputValue(task.dueDate)) {
        return task.dueDate;
    }

    return dueDate === '' ? null : `${dueDate}T00:00:00`;
}

function getLoadErrorMessage(error: unknown): string {
    if (error instanceof TasksApiError && error.statusCode === 404) {
        return 'La tarea ya no está disponible.';
    }

    return 'No se pudo cargar la tarea para editarla.';
}