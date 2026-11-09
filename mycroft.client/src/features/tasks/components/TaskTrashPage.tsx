import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useTaskTrash } from '../hooks/useTaskTrash';
import { TaskTrashApiError } from '../services/taskTrashApi';
import type { TrashTaskDto } from '../types/trashTaskDto';
import './TaskTrashPage.css';

const RESTORATION_WINDOW_MS = 30 * 24 * 60 * 60 * 1000;

function isPastRestorationWindow(deletedAt: string): boolean {
    const deletedAtTime = Date.parse(deletedAt);
    return Number.isFinite(deletedAtTime)
        && Date.now() > deletedAtTime + RESTORATION_WINDOW_MS;
}

function formatUtcDate(deletedAt: string): string {
    const date = new Date(deletedAt);
    if (!Number.isFinite(date.getTime())) {
        return deletedAt;
    }

    return `${new Intl.DateTimeFormat('es-ES', {
        dateStyle: 'medium',
        timeStyle: 'short',
        timeZone: 'UTC',
    }).format(date)} UTC`;
}

function getRestoreErrorMessage(error: unknown): string {
    if (!(error instanceof TaskTrashApiError)) {
        return 'No se pudo restaurar la tarea.';
    }

    switch (error.statusCode) {
        case 403:
            return 'No tienes permiso para restaurar esta tarea.';
        case 404:
            return 'La tarea ya no está disponible en la papelera.';
        case 409:
            return 'La tarea ya no se puede restaurar.';
        default:
            return 'No se pudo restaurar la tarea.';
    }
}

function getListErrorMessage(error: unknown): string {
    if (!(error instanceof TaskTrashApiError)) {
        return 'No se pudo cargar la papelera.';
    }

    switch (error.statusCode) {
        case 403:
            return 'No tienes permiso para consultar la papelera.';
        case 404:
            return 'La papelera ya no está disponible.';
        case 409:
            return 'No se pudo completar la consulta de la papelera.';
        default:
            return 'No se pudo cargar la papelera.';
    }
}

export function TaskTrashPage() {
    const { trashQuery, restoreMutation } = useTaskTrash();
    const [expiredTaskId, setExpiredTaskId] = useState<string | null>(null);

    function restoreTask(task: TrashTaskDto): void {
        restoreMutation.reset();
        if (isPastRestorationWindow(task.deletedAt)) {
            setExpiredTaskId(task.id);
            return;
        }

        setExpiredTaskId(null);
        restoreMutation.mutate(task.id);
    }

    function refreshAfterRestoreError(): void {
        restoreMutation.reset();
        void trashQuery.refetch();
    }

    return (
        <main className="task-trash-page">
            <header className="task-trash-page__header">
                <div>
                    <p className="task-trash-page__eyebrow">TAREAS / RESTAURACIÓN</p>
                    <h1>Papelera</h1>
                    <p className="task-trash-page__summary">
                        Tareas eliminadas que todavía pueden restaurarse.
                    </p>
                </div>
                <Link className="task-trash-page__back-link" to="/tasks">Volver a tareas</Link>
            </header>

            {trashQuery.isPending ? (
                <p className="task-trash-page__feedback" role="status">Cargando papelera...</p>
            ) : trashQuery.isError ? (
                <div className="task-trash-page__feedback task-trash-page__feedback--error" role="alert">
                    <span>{getListErrorMessage(trashQuery.error)}</span>
                    <button type="button" onClick={() => void trashQuery.refetch()}>Reintentar</button>
                </div>
            ) : trashQuery.data.items.length === 0 ? (
                <p className="task-trash-page__empty">La papelera está vacía.</p>
            ) : (
                <ul className="task-trash-list" aria-label="Tareas en la papelera">
                    {trashQuery.data.items.map(task => {
                        const expired = isPastRestorationWindow(task.deletedAt)
                            || expiredTaskId === task.id;
                        const restoreError = restoreMutation.error !== null
                            && restoreMutation.variables === task.id
                            ? restoreMutation.error
                            : null;
                        const canRefreshAfterError = restoreError instanceof TaskTrashApiError
                            && (restoreError.statusCode === 404 || restoreError.statusCode === 409);

                        return (
                            <li className="task-trash-item" key={task.id}>
                                <div className="task-trash-item__details">
                                    <h2>{task.title}</h2>
                                    <p>
                                        Eliminada{' '}
                                        <time dateTime={task.deletedAt}>{formatUtcDate(task.deletedAt)}</time>
                                    </p>
                                </div>
                                <div className="task-trash-item__action">
                                    {expired ? (
                                        <span className="task-trash-item__unavailable">
                                            Restauración no disponible: han pasado más de 30 días.
                                        </span>
                                    ) : (
                                        <button
                                            type="button"
                                            disabled={restoreMutation.isPending}
                                            onClick={() => restoreTask(task)}
                                        >
                                            {restoreMutation.isPending && restoreMutation.variables === task.id
                                                ? 'Restaurando...'
                                                : 'Restaurar'}
                                        </button>
                                    )}
                                </div>
                                {restoreError !== null && (
                                    <div className="task-trash-item__error" role="alert">
                                        <span>{getRestoreErrorMessage(restoreError)}</span>
                                        {canRefreshAfterError && (
                                            <button type="button" onClick={refreshAfterRestoreError}>
                                                Actualizar lista
                                            </button>
                                        )}
                                    </div>
                                )}
                            </li>
                        );
                    })}
                </ul>
            )}
        </main>
    );
}