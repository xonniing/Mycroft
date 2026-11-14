import { useEffect, useRef, useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { Link } from 'react-router-dom';
import {
    flexRender,
    getCoreRowModel,
    useReactTable,
} from '@tanstack/react-table';
import type {
    ColumnDef,
    SortingState,
    Updater,
} from '@tanstack/react-table';
import type {
    SortDirection,
    TaskListItem,
    TaskSortField,
} from '../types/taskDto';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { TasksApiError, tasksApi } from '../services/tasksApi';
import { TaskEditModal } from './TaskEditModal';
import './TaskDataGrid.css';

interface TaskDataGridProps {
    items: TaskListItem[];
    sortBy: TaskSortField;
    sortDirection: SortDirection;
    onSortChange: (sortBy: TaskSortField, sortDirection: SortDirection) => void;
}

/** Renders the reusable server-sorted task grid. */
export function TaskDataGrid({
    items,
    sortBy,
    sortDirection,
    onSortChange,
}: TaskDataGridProps) {
    const { accessToken } = useAuthSession();
    const queryClient = useQueryClient();
    const [taskToEdit, setTaskToEdit] = useState<TaskListItem | null>(null);
    const editTriggerRef = useRef<HTMLButtonElement | null>(null);
    const deleteTask = useMutation({
        mutationFn: (taskId: string) => {
            if (accessToken === null) {
                throw new TasksApiError(0, 'Se requiere una sesión para eliminar la tarea.');
            }

            return tasksApi.deleteTask(accessToken, taskId);
        },
        onSuccess: async () => {
            await queryClient.invalidateQueries({ queryKey: ['tasks'] });
        },
    });

    useEffect(() => {
        if (taskToEdit === null) {
            editTriggerRef.current?.focus();
        }
    }, [taskToEdit]);

    function confirmDelete(task: TaskListItem): void {
        const confirmed = window.confirm(
            `¿Enviar «${task.title}» a la papelera? El creador podrá restaurarla durante 30 días.`,
        );
        if (confirmed) {
            deleteTask.mutate(task.id);
        }
    }

    function recoverDeleteFailure(): void {
        const taskId = deleteTask.variables;
        if (taskId === undefined) {
            return;
        }

        if (deleteTask.error instanceof TasksApiError && deleteTask.error.statusCode === 404) {
            deleteTask.reset();
            void queryClient.invalidateQueries({ queryKey: ['tasks'] });
            return;
        }

        deleteTask.mutate(taskId);
    }

    const columns: ColumnDef<TaskListItem>[] = [
        {
            accessorKey: 'title',
            header: ({ column }) => (
                <button type="button" onClick={column.getToggleSortingHandler()}>
                    Tarea
                </button>
            ),
        },
        {
            accessorKey: 'status',
            header: ({ column }) => (
                <button type="button" onClick={column.getToggleSortingHandler()}>
                    Estado
                </button>
            ),
            cell: ({ getValue }) => formatStatus(getValue<string>()),
        },
        {
            accessorKey: 'estimatedHours',
            header: ({ column }) => (
                <button type="button" onClick={column.getToggleSortingHandler()}>
                    Horas estimadas
                </button>
            ),
            cell: ({ getValue }) => `${getValue<number>()} h`,
        },
        {
            accessorKey: 'dueDate',
            header: ({ column }) => (
                <button type="button" onClick={column.getToggleSortingHandler()}>
                    Vencimiento
                </button>
            ),
            cell: ({ getValue }) => formatDate(getValue<string | null>()),
        },
        {
            accessorKey: 'createdAt',
            header: 'Fecha de creación',
            cell: ({ getValue }) => formatCreationDate(getValue<string>()),
        },
        {
            id: 'actions',
            header: 'Acciones',
            cell: ({ row }) => (
                <div className="task-grid-actions">
                    <button
                        className="task-grid-edit-button"
                        type="button"
                        title="Editar"
                        aria-label={`Editar ${row.original.title}`}
                        onClick={event => {
                            editTriggerRef.current = event.currentTarget;
                            setTaskToEdit(row.original);
                        }}
                    >
                        <svg aria-hidden="true" focusable="false" viewBox="0 0 24 24">
                            <path d="M12 20h9" />
                            <path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L8 18l-4 1 1-4Z" />
                        </svg>
                    </button>
                    <button
                        className="task-grid-delete-button"
                        type="button"
                        disabled={deleteTask.isPending}
                        title={deleteTask.isPending ? 'Eliminando...' : 'Eliminar'}
                        aria-label={`Enviar ${row.original.title} a la papelera`}
                        onClick={() => confirmDelete(row.original)}
                    >
                        <svg aria-hidden="true" focusable="false" viewBox="0 0 24 24">
                            <path d="M3 6h18" />
                            <path d="M8 6V4h8v2" />
                            <path d="m19 6-1 14H6L5 6" />
                            <path d="M10 11v5M14 11v5" />
                        </svg>
                    </button>
                    <Link
                        className="task-grid-history-button"
                        to={`/tasks/${row.original.id}/history`}
                        title="Historial"
                        aria-label={`Ver historial de ${row.original.title}`}
                    >
                        <svg aria-hidden="true" focusable="false" viewBox="0 0 24 24">
                            <path d="M3 6a2 2 0 0 1 2-2h5l2 2h7a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2Z" />
                            <path d="M3 10h18" />
                        </svg>
                    </Link>
                </div>
            ),
        },
    ];
    const sorting: SortingState = [{ id: sortBy, desc: sortDirection === 'desc' }];

    const table = useReactTable({
        data: items,
        columns,
        getCoreRowModel: getCoreRowModel(),
        manualSorting: true,
        enableMultiSort: false,
        state: { sorting },
        onSortingChange: (updater: Updater<SortingState>) => {
            const nextSorting = typeof updater === 'function' ? updater(sorting) : updater;
            const nextSort = nextSorting[0];
            if (nextSort !== undefined) {
                onSortChange(nextSort.id as TaskSortField, nextSort.desc ? 'desc' : 'asc');
            }
        },
    });

    return (
        <>
            {deleteTask.isError && deleteTask.variables !== undefined && (
                <div className="tasks-feedback error" role="alert">
                    <span>{getDeleteErrorMessage(deleteTask.error)}</span>
                    <button
                        type="button"
                        onClick={recoverDeleteFailure}
                    >
                        {deleteTask.error instanceof TasksApiError && deleteTask.error.statusCode === 404
                            ? 'Actualizar lista'
                            : 'Reintentar'}
                    </button>
                </div>
            )}
            <div className="task-grid-scroll" role="region" aria-label="Lista de tareas" tabIndex={0}>
                <table className="task-grid">
                    <thead>
                        {table.getHeaderGroups().map(headerGroup => (
                            <tr key={headerGroup.id}>
                                {headerGroup.headers.map(header => {
                                    const sorted = header.column.getIsSorted();
                                    const direction = sorted === 'asc'
                                        ? 'ascendente'
                                        : sorted === 'desc'
                                            ? 'descendente'
                                            : undefined;

                                    return (
                                        <th
                                            key={header.id}
                                            scope="col"
                                            aria-sort={sorted === false ? 'none' : sorted === 'asc' ? 'ascending' : 'descending'}
                                        >
                                            <span className="task-grid-heading">
                                                {flexRender(header.column.columnDef.header, header.getContext())}
                                                {direction !== undefined && (
                                                    <span className="task-grid-sort-state">{direction}</span>
                                                )}
                                            </span>
                                        </th>
                                    );
                                })}
                            </tr>
                        ))}
                    </thead>
                    <tbody>
                        {items.length === 0 ? (
                            <tr>
                                <td className="task-grid-empty" colSpan={columns.length}>
                                    No hay tareas para estos filtros.
                                </td>
                            </tr>
                        ) : table.getRowModel().rows.map(row => (
                            <tr key={row.id}>
                                {row.getVisibleCells().map(cell => (
                                    <td key={cell.id}>
                                        {flexRender(cell.column.columnDef.cell, cell.getContext())}
                                    </td>
                                ))}
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
            {taskToEdit !== null && (
                <TaskEditModal
                    taskTitle={taskToEdit.title}
                    onClose={() => setTaskToEdit(null)}
                />
            )}
        </>
    );
}

function getDeleteErrorMessage(error: unknown): string {
    if (error instanceof TasksApiError) {
        if (error.statusCode === 403) {
            return 'No tienes permiso para eliminar esta tarea. Puedes revisar tu acceso e intentarlo de nuevo.';
        }
        if (error.statusCode === 404) {
            return 'La tarea ya no está disponible. Puedes volver a intentarlo para actualizar la lista.';
        }
        if (error.statusCode === 0) {
            return 'No se pudo completar el borrado por un problema de conexión.';
        }
    }

    return 'No se pudo eliminar la tarea.';
}

function formatStatus(status: string): string {
    const labels: Record<string, string> = {
        ToDo: 'Por hacer',
        InProgress: 'En curso',
        InReview: 'En revisión',
        Done: 'Completada',
        Blocked: 'Bloqueada',
    };

    return labels[status] ?? status;
}

function formatDate(value: string | null): string {
    if (value === null) {
        return 'Sin fecha';
    }

    const date = new Date(value);
    return Number.isNaN(date.getTime())
        ? value
        : new Intl.DateTimeFormat('es-ES').format(date);
}

function formatCreationDate(value: string): string {
    const dateParts = /^(\d{4})-(\d{2})-(\d{2})/.exec(value);
    if (dateParts === null) {
        return value;
    }

    return `${dateParts[3]}/${dateParts[2]}/${dateParts[1]}`;
}