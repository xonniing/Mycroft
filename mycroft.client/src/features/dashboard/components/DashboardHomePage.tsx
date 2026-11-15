import { Link } from 'react-router-dom';
import { useDashboardSummary } from '../hooks/useDashboardSummary';
import type {
    ActivityFeedAction,
    ActivityFieldChange,
    ActivityItemResponse,
    TaskStatus,
} from '../types/dashboardDto';
import './DashboardHomePage.css';

const ACTION_LABELS: Record<ActivityFeedAction, string> = {
    TaskCreated: 'creó la tarea',
    TaskAssigned: 'actualizó la asignación de',
    TaskStatusChanged: 'cambió el estado de',
    TaskUpdated: 'actualizó la tarea',
    CommentCreated: 'comentó en',
    TaskSoftDeleted: 'eliminó la tarea',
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

function formatLocalDate(value: string): string {
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
        return value;
    }

    return new Intl.DateTimeFormat('es', {
        dateStyle: 'medium',
        timeStyle: 'short',
    }).format(date);
}

function ActivityItem({ item }: { item: ActivityItemResponse }) {
    const isDeleted = item.action === 'TaskSoftDeleted';
    const title = isDeleted
        ? <span className="dashboard-activity__task">{item.taskTitle}</span>
        : <Link className="dashboard-activity__task" to={`/tasks/${encodeURIComponent(item.taskId)}/history`}>{item.taskTitle}</Link>;
    const changes = (item.changes ?? []).filter(change => item.action !== 'TaskStatusChanged' || change.field !== 'Status');

    return (
        <li className="dashboard-activity__item">
            <div className="dashboard-activity__copy">
                <p>
                    <strong>{item.actorName}</strong> {ACTION_LABELS[item.action]} {title}
                </p>
                {item.action === 'TaskStatusChanged' && item.previousStatus !== null && item.newStatus !== null && (
                    <p className="dashboard-activity__transition">
                        {STATUS_LABELS[item.previousStatus]} <span aria-hidden="true">→</span> {STATUS_LABELS[item.newStatus]}
                    </p>
                )}
                {changes.map((change, index) => (
                    <p className="dashboard-activity__transition" key={`${change.field}-${index}`}>
                        <strong>{FIELD_LABELS[change.field] ?? change.field}:</strong>{' '}
                        Anterior: {formatChangeValue(change.field, change.previousValue)}; Nuevo: {formatChangeValue(change.field, change.newValue)}
                    </p>
                ))}
            </div>
            <time className="dashboard-activity__date" dateTime={item.createdAt}>
                {formatLocalDate(item.createdAt)}
            </time>
        </li>
    );
}

function formatChangeValue(field: string, value: ActivityFieldChange['previousValue']): string {
    if (value === null) return 'Sin valor';
    if (field === 'Status' && typeof value === 'string' && value in STATUS_LABELS) {
        return STATUS_LABELS[value as TaskStatus];
    }
    return String(value);
}

export function DashboardHomePage() {
    const { summary, activity } = useDashboardSummary();

    return (
        <div className="dashboard-home">
            <header className="dashboard-home__header">
                <p>WORKSPACE</p>
                <h1>Home</h1>
            </header>

            <section className="dashboard-metrics" aria-label="Indicadores de tareas">
                <article className="dashboard-metric" aria-labelledby="pending-tasks-title">
                    <h2 id="pending-tasks-title">Mis tareas pendientes</h2>
                    {summary.isLoading && <p role="status">Cargando...</p>}
                    {summary.error !== null && (
                        <div className="dashboard-error" role="alert">
                            <p>{summary.error}</p>
                            <button type="button" onClick={summary.retry}>Reintentar</button>
                        </div>
                    )}
                    {!summary.isLoading && summary.error === null && summary.data !== null && (
                        <p className="dashboard-metric__value" aria-label={`${summary.data.pendingTasksCount} tareas pendientes`}>
                            {summary.data.pendingTasksCount}
                        </p>
                    )}
                </article>
                <article className="dashboard-metric dashboard-metric--blocked" aria-labelledby="blocked-tasks-title">
                    <h2 id="blocked-tasks-title">Tareas bloqueadas</h2>
                    {summary.isLoading && <p role="status">Cargando...</p>}
                    {summary.error !== null && (
                        <div className="dashboard-error" role="alert">
                            <p>{summary.error}</p>
                            <button type="button" onClick={summary.retry}>Reintentar</button>
                        </div>
                    )}
                    {!summary.isLoading && summary.error === null && summary.data !== null && (
                        <p className="dashboard-metric__value" aria-label={`${summary.data.blockedTasksCount} tareas bloqueadas`}>
                            {summary.data.blockedTasksCount}
                        </p>
                    )}
                </article>
            </section>

            <section className="dashboard-activity" aria-labelledby="dashboard-activity-title">
                <div className="dashboard-activity__heading">
                    <div>
                        <p>TRAZABILIDAD</p>
                        <h2 id="dashboard-activity-title">Actividad reciente</h2>
                    </div>
                </div>
                {activity.isLoading && <p className="dashboard-feedback" role="status">Cargando actividad...</p>}
                {activity.error !== null && (
                    <div className="dashboard-feedback dashboard-feedback--error" role="alert">
                        <p>{activity.error}</p>
                        <button type="button" onClick={activity.retry}>Reintentar</button>
                    </div>
                )}
                {!activity.isLoading && activity.error === null && activity.data?.length === 0 && (
                    <p className="dashboard-feedback">Todavía no hay actividad.</p>
                )}
                {!activity.isLoading && activity.error === null && activity.data !== null && activity.data.length > 0 && (
                    <ol className="dashboard-activity__list">
                        {activity.data.slice(0, 5).map((item, index) => (
                            <ActivityItem key={`${item.taskId}-${item.action}-${item.createdAt}-${index}`} item={item} />
                        ))}
                    </ol>
                )}
            </section>
        </div>
    );
}