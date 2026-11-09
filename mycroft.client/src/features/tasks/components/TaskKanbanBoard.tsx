import { useState, useRef, type FormEvent, type KeyboardEvent } from 'react';
import { Link } from 'react-router-dom';
import {
    DndContext,
    KeyboardSensor,
    PointerSensor,
    closestCenter,
    useDraggable,
    useDroppable,
    useSensor,
    useSensors,
    type CollisionDetection,
    type DragEndEvent,
    type KeyboardCoordinateGetter,
} from '@dnd-kit/core';
import { useQueries } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { useChangeTaskStatus } from '../hooks/useChangeTaskStatus';
import { tasksApi } from '../services/tasksApi';
import { TASK_STATUSES, type TaskListItem, type TaskStatus } from '../types/taskDto';
import './TaskKanbanBoard.css';

const PAGE_SIZE = 50;

const STATUS_LABELS: Record<TaskStatus, string> = {
    ToDo: 'Por hacer',
    InProgress: 'En curso',
    InReview: 'En revisión',
    Done: 'Completada',
    Blocked: 'Bloqueada',
};

const ALLOWED_TRANSITIONS: Record<TaskStatus, TaskStatus[]> = {
    ToDo: ['InProgress', 'Blocked'],
    InProgress: ['ToDo', 'InReview', 'Blocked'],
    InReview: ['InProgress', 'Done', 'Blocked'],
    Done: [],
    Blocked: ['ToDo', 'InProgress'],
};

const columnCollisionDetection: CollisionDetection = args => {
    const statusColumns = args.droppableContainers.filter(container => isTaskStatus(container.id));
    return closestCenter({ ...args, droppableContainers: statusColumns });
};

const keyboardCoordinateGetter: KeyboardCoordinateGetter = (event, { currentCoordinates, context }) => {
    if (event.code !== 'ArrowLeft' && event.code !== 'ArrowRight') return;

    const activeStatus = context.active?.data.current?.status;
    if (!isTaskStatus(activeStatus)) return;

    const currentStatus = context.over !== null && isTaskStatus(context.over.id)
        ? context.over.id
        : activeStatus;
    const currentIndex = TASK_STATUSES.indexOf(currentStatus);
    const direction = event.code === 'ArrowRight' ? 1 : -1;
    const activeRect = context.collisionRect;

    if (activeRect === null) return currentCoordinates;

    for (let index = currentIndex + direction; index >= 0 && index < TASK_STATUSES.length; index += direction) {
        const targetStatus = TASK_STATUSES[index];
        if (!ALLOWED_TRANSITIONS[activeStatus].includes(targetStatus)) continue;

        const targetRect = context.droppableRects.get(targetStatus);
        if (targetRect === undefined) continue;

        return {
            x: targetRect.left + (targetRect.width - activeRect.width) / 2,
            y: targetRect.top + (targetRect.height - activeRect.height) / 2,
        };
    }

    return currentCoordinates;
};

/** Shows all tenant tasks in five status columns and supports accessible status changes. */
export function TaskKanbanBoard() {
    const { accessToken } = useAuthSession();
    const changeStatus = useChangeTaskStatus();
    const [blockedTask, setBlockedTask] = useState<TaskListItem | null>(null);
    const [blockedReason, setBlockedReason] = useState('');
    const [feedback, setFeedback] = useState<string | null>(null);
    const [announcement, setAnnouncement] = useState('');
    const dialogRef = useRef<HTMLElement>(null);
    const sensors = useSensors(
        useSensor(PointerSensor),
        useSensor(KeyboardSensor, { coordinateGetter: keyboardCoordinateGetter }),
    );
    const statusQueries = useQueries({
        queries: TASK_STATUSES.map(status => ({
            queryKey: ['task-kanban', accessToken, status] as const,
            queryFn: ({ signal }: { signal: AbortSignal }) => {
                if (accessToken === null) {
                    throw new Error('Se requiere una sesión para cargar las tareas.');
                }

                return getAllTasksForStatus(accessToken, status, signal);
            },
            enabled: accessToken !== null,
        })),
    });
    const isPending = statusQueries.some(query => query.isPending);
    const error = statusQueries.find(query => query.isError)?.error;
    const taskCount = statusQueries.reduce((total, query) => total + (query.data?.length ?? 0), 0);
    const allTasks = statusQueries.flatMap(query => query.data ?? []);

    async function moveTask(task: TaskListItem, newStatus: TaskStatus, comment: string | null): Promise<boolean> {
        setFeedback(null);
        setAnnouncement('');

        try {
            await changeStatus.mutateAsync({
                task,
                request: { newStatus, comment },
            });
            setAnnouncement(`${task.title} ahora está en ${STATUS_LABELS[newStatus]}.`);
            return true;
        } catch (moveError: unknown) {
            setFeedback(moveError instanceof Error
                ? moveError.message
                : 'No se pudo cambiar el estado de la tarea.');
            return false;
        }
    }

    function handleDragEnd(event: DragEndEvent): void {
        const taskId = String(event.active.id);
        const task = allTasks.find(item => item.id === taskId);
        const targetStatus = event.over !== null && isTaskStatus(event.over.id) ? event.over.id : null;

        if (task === undefined || targetStatus === null || !ALLOWED_TRANSITIONS[task.status].includes(targetStatus)) {
            return;
        }

        if (targetStatus === 'Blocked') {
            setBlockedTask(task);
            setBlockedReason('');
            return;
        }

        void moveTask(task, targetStatus, null);
    }

    async function submitBlockedTransition(event: FormEvent<HTMLFormElement>): Promise<void> {
        event.preventDefault();
        if (blockedTask === null || blockedReason.trim().length === 0 || blockedReason.length > 255) return;

        if (await moveTask(blockedTask, 'Blocked', blockedReason)) {
            setBlockedTask(null);
            setBlockedReason('');
        }
    }

    function handleDialogKeyDown(event: KeyboardEvent<HTMLElement>): void {
        if (event.key === 'Escape' && !changeStatus.isPending) {
            event.preventDefault();
            setBlockedTask(null);
            setBlockedReason('');
            return;
        }

        if (event.key !== 'Tab') return;
        const focusableElements = dialogRef.current?.querySelectorAll<HTMLElement>(
            'button:not([disabled]), input:not([disabled])',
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

    if (isPending) {
        return <p className="task-kanban-feedback" role="status">Cargando tablero...</p>;
    }

    if (error !== undefined) {
        return (
            <div className="task-kanban-feedback task-kanban-feedback--error" role="alert">
                <span>{error instanceof Error ? error.message : 'No se pudo cargar el tablero.'}</span>
                <button
                    type="button"
                    onClick={() => void Promise.all(statusQueries.map(query => query.refetch()))}
                >
                    Reintentar
                </button>
            </div>
        );
    }

    return (
        <section className="task-kanban" aria-label="Tablero Kanban de tareas">
            <div className="task-kanban__summary">{taskCount} tareas</div>
            {feedback !== null && <p className="task-kanban-feedback task-kanban-feedback--error" role="alert">{feedback}</p>}
            <p className="task-kanban-sr-only" role="status" aria-live="polite">{announcement}</p>
            <DndContext
                sensors={sensors}
                collisionDetection={columnCollisionDetection}
                onDragEnd={handleDragEnd}
                accessibility={{
                    screenReaderInstructions: {
                        draggable: 'Presiona espacio para iniciar. Usa las flechas izquierda y derecha para elegir una columna permitida y espacio para confirmar. Presiona Escape para cancelar.',
                    },
                }}
            >
                <div className="task-kanban-scroll">
                    <div className="task-kanban-columns">
                        {TASK_STATUSES.map((status, index) => (
                            <TaskKanbanColumn
                                key={status}
                                status={status}
                                tasks={statusQueries[index].data ?? []}
                            />
                        ))}
                    </div>
                </div>
            </DndContext>

            {blockedTask !== null && (
                <div className="task-kanban-dialog-overlay">
                    <section
                        ref={dialogRef}
                        className="task-kanban-dialog"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="task-blocked-title"
                        onKeyDown={handleDialogKeyDown}
                    >
                        <p className="task-kanban-dialog__eyebrow">CAMBIO DE ESTADO</p>
                        <h2 id="task-blocked-title">Bloquear tarea</h2>
                        <p className="task-kanban-dialog__task">{blockedTask.title}</p>
                        <form onSubmit={submitBlockedTransition}>
                            <label htmlFor="task-blocked-reason">Motivo del bloqueo</label>
                            <textarea
                                id="task-blocked-reason"
                                autoFocus
                                rows={4}
                                maxLength={255}
                                value={blockedReason}
                                aria-invalid={blockedReason.trim().length === 0 || blockedReason.length > 255}
                                aria-describedby="task-blocked-reason-help"
                                onChange={event => setBlockedReason(event.target.value)}
                            />
                            <p id="task-blocked-reason-help" className="task-kanban-dialog__hint">
                                {blockedReason.length}/255. El motivo no puede estar vacío ni contener solo espacios.
                            </p>
                            <div className="task-kanban-dialog__actions">
                                <button
                                    type="button"
                                    className="task-kanban-dialog__cancel"
                                    disabled={changeStatus.isPending}
                                    onClick={() => {
                                        setBlockedTask(null);
                                        setBlockedReason('');
                                    }}
                                >
                                    Cancelar
                                </button>
                                <button
                                    type="submit"
                                    className="task-kanban-dialog__confirm"
                                    disabled={changeStatus.isPending || blockedReason.trim().length === 0 || blockedReason.length > 255}
                                >
                                    {changeStatus.isPending ? 'Guardando...' : 'Confirmar bloqueo'}
                                </button>
                            </div>
                        </form>
                    </section>
                </div>
            )}
        </section>
    );
}

function TaskKanbanColumn({ status, tasks }: { status: TaskStatus; tasks: TaskListItem[] }) {
    const { isOver, setNodeRef } = useDroppable({ id: status, data: { status } });

    return (
        <section
            ref={setNodeRef}
            className="task-kanban-column"
            data-status={status}
            data-over={isOver || undefined}
            aria-labelledby={`task-kanban-column-${status}`}
        >
            <header className="task-kanban-column__header">
                <h2 id={`task-kanban-column-${status}`}>{STATUS_LABELS[status]}</h2>
                <span>{tasks.length}</span>
            </header>
            <div className="task-kanban-column__items">
                {tasks.length === 0 ? (
                    <p className="task-kanban-column__empty">Sin tareas</p>
                ) : tasks.map(task => <TaskKanbanCard key={task.id} task={task} />)}
            </div>
        </section>
    );
}

function TaskKanbanCard({ task }: { task: TaskListItem }) {
    const { attributes, isDragging, listeners, setActivatorNodeRef, setNodeRef, transform } = useDraggable({
        id: task.id,
        data: { status: task.status },
    });
    const style = transform === null
        ? undefined
        : { transform: `translate3d(${transform.x}px, ${transform.y}px, 0)` };

    return (
        <article
            ref={setNodeRef}
            className="task-kanban-card"
            data-dragging={isDragging || undefined}
            style={style}
        >
            <button
                ref={setActivatorNodeRef}
                type="button"
                className="task-kanban-card__drag-handle"
                {...attributes}
                {...listeners}
                aria-label={`Mover tarea ${task.title}. Estado actual: ${STATUS_LABELS[task.status]}.`}
            >
                Mover
            </button>
            <h3>{task.title}</h3>
            <div className="task-kanban-card__details">
                <span>{task.estimatedHours} h estimadas</span>
                {task.dueDate !== null && <time dateTime={task.dueDate}>{formatDate(task.dueDate)}</time>}
            </div>
            <Link
                className="task-kanban-card__history-link"
                to={`/tasks/${encodeURIComponent(task.id)}/history`}
                aria-label={`Ver historial de ${task.title}`}
            >
                Historial
            </Link>
        </article>
    );
}

async function getAllTasksForStatus(
    accessToken: string,
    status: TaskStatus,
    signal: AbortSignal,
): Promise<TaskListItem[]> {
    const tasks: TaskListItem[] = [];

    for (let page = 1; ; page += 1) {
        const result = await tasksApi.getTasks(
            accessToken,
            { status, page, pageSize: PAGE_SIZE },
            signal,
        );
        tasks.push(...result.items);

        if (result.items.length === 0 || page * result.pageSize >= result.totalCount) {
            return tasks;
        }
    }
}

function isTaskStatus(value: unknown): value is TaskStatus {
    return typeof value === 'string' && TASK_STATUSES.includes(value as TaskStatus);
}

function formatDate(value: string): string {
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? value : new Intl.DateTimeFormat('es', { dateStyle: 'medium' }).format(date);
}