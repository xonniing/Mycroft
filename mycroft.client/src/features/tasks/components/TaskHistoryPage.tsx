import { Link, useParams } from 'react-router-dom';
import { useTaskHistory } from '../hooks/useTaskHistory';
import type { TaskHistoryAction, TaskHistoryEvent } from '../types/taskHistory';
import type { TaskStatus } from '../types/taskDto';
import './TaskHistoryPage.css';

const ACTION_LABELS: Record<TaskHistoryAction, string> = {
    TaskCreated: 'Tarea creada',
    TaskStatusChanged: 'Estado cambiado',
    TaskUpdated: 'Tarea actualizada',
    TaskAssigned: 'Tarea asignada',
    CommentCreated: 'Comentario nuevo',
    TaskSoftDeleted: 'Tarea enviada a la papelera',
};

const STATUS_LABELS: Record<TaskStatus, string> = {
    ToDo: 'Pendiente',
    InProgress: 'En curso',
    InReview: 'En revisión',
    Done: 'Completada',
    Blocked: 'Bloqueada',
};

const FIELD_LABELS: Record<string, string> = {
    Title: 'Título',
    Description: 'Descripción',
    EstimatedHours: 'Horas estimadas',
    ProjectId: 'Proyecto',
    Status: 'Estado',
    BlockedReason: 'Motivo del bloqueo',
};

/** Presents the immutable history of one task. */
export function TaskHistoryPage() {
    const { taskId } = useParams<{ taskId: string }>();
    const historyQuery = useTaskHistory(taskId);
    const taskTitle = historyQuery.data?.[0]?.taskTitle;

    return (
        <main className="task-history-page">
            <header className="task-history-page__header">
                <div>
                    <p className="task-history-page__eyebrow">TAREAS / HISTORIAL</p>
                    <h1>Historial de actividad</h1>
                    {taskTitle !== undefined && <p className="task-history-page__title">{taskTitle}</p>}
                </div>
                <Link className="task-history-page__back-link" to="/tasks">Volver a tareas</Link>
            </header>

            {historyQuery.isPending ? (
                <p className="task-history-page__feedback" role="status">Cargando historial...</p>
            ) : historyQuery.isError ? (
                <div className="task-history-page__feedback task-history-page__feedback--error" role="alert">
                    <span>{historyQuery.error instanceof Error
                        ? historyQuery.error.message
                        : 'No se pudo cargar el historial de la tarea.'}</span>
                    <button type="button" onClick={() => void historyQuery.refetch()}>Reintentar</button>
                </div>
            ) : historyQuery.data.length === 0 ? (
                <p className="task-history-page__empty">No hay actividad registrada para esta tarea.</p>
            ) : (
                <ol className="task-history-list">
                    {historyQuery.data.map((event, index) => (
                        <TaskHistoryItem key={`${event.action}-${event.createdAt}-${index}`} event={event} />
                    ))}
                </ol>
            )}
        </main>
    );
}

function TaskHistoryItem({ event }: { event: TaskHistoryEvent }) {
    const eventAction = event.action === 'TaskStatusChanged'
        ? `${ACTION_LABELS[event.action]}: ${STATUS_LABELS[event.previousStatus]} → ${STATUS_LABELS[event.newStatus]}`
        : event.action === 'TaskCreated' && event.newStatus !== null
            ? `${ACTION_LABELS[event.action]}: ${STATUS_LABELS[event.newStatus]}`
            : ACTION_LABELS[event.action];
    const blockedReason = (event.action === 'TaskStatusChanged' && event.newStatus === 'Blocked')
        || (event.action === 'TaskCreated' && event.newStatus === 'Blocked')
        ? event.reason
        : null;
    const changes = (event.action === 'TaskUpdated' || event.action === 'TaskStatusChanged')
        ? (event.changes ?? []).filter(change => event.action !== 'TaskStatusChanged' || change.field !== 'Status')
        : [];

    return (
        <li className="task-history-event" data-action={event.action}>
            <span className="task-history-event__marker" aria-hidden="true" />
            <article className="task-history-event__body">
                <header className="task-history-event__header">
                    <h2>{eventAction}</h2>
                    <time dateTime={event.createdAt}>{formatLocalDate(event.createdAt)}</time>
                </header>
                <dl className="task-history-event__details">
                    <div>
                        <dt>Actor</dt>
                        <dd>{event.actorName}</dd>
                    </div>
                    <div>
                        <dt>Tarea</dt>
                        <dd>{event.taskId}</dd>
                    </div>
                    <div>
                        <dt>Título histórico</dt>
                        <dd>{event.taskTitle}</dd>
                    </div>
                </dl>
                {blockedReason !== null && (
                    <p className="task-history-event__reason">
                        <span>Motivo del bloqueo</span>
                        {blockedReason}
                    </p>
                )}
                {changes.length > 0 && (
                    <dl className="task-history-event__changes">
                        {changes.map((change, index) => (
                            <div key={`${change.field}-${index}`}>
                                <dt>{FIELD_LABELS[change.field] ?? change.field}</dt>
                                <dd>
                                    <span>Anterior: {formatFieldValue(change.field, change.previousValue)}</span>
                                    <span>Nuevo: {formatFieldValue(change.field, change.newValue)}</span>
                                </dd>
                            </div>
                        ))}
                    </dl>
                )}
            </article>
        </li>
    );
}

function formatFieldValue(field: string, value: string | number | null): string {
    if (value === null) return 'Sin valor';
    if (field === 'Status' && typeof value === 'string' && value in STATUS_LABELS) {
        return STATUS_LABELS[value as TaskStatus];
    }
    return String(value);
}

function formatLocalDate(value: string): string {
    const date = new Date(value);
    return Number.isNaN(date.getTime())
        ? value
        : new Intl.DateTimeFormat(undefined, { dateStyle: 'medium', timeStyle: 'short' }).format(date);
}