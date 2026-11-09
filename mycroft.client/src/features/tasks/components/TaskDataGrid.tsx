import { useMutation, useQueryClient } from '@tanstack/react-query';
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
            id: 'actions',
            header: 'Acciones',
            cell: ({ row }) => (
                <button
                    className="task-grid-delete-button"
                    type="button"
                    disabled={deleteTask.isPending}
                    aria-label={`Enviar ${row.original.title} a la papelera`}
                    onClick={() => confirmDelete(row.original)}
                >
                    {deleteTask.isPending ? 'Eliminando…' : 'Eliminar'}
                </button>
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