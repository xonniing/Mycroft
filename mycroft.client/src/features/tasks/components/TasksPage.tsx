import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { AssigneeFilter } from './AssigneeFilter';
import { useProjects } from '../hooks/useProjects';
import { useTasks } from '../hooks/useTasks';
import type {
    SortDirection,
    TaskListFilters,
    TaskSortField,
    TaskStatus,
} from '../types/taskDto';
import { TASK_STATUSES } from '../types/taskDto';
import { TaskDataGrid } from './TaskDataGrid';
import { TaskKanbanBoard } from './TaskKanbanBoard';

const TASK_SORT_FIELDS: TaskSortField[] = ['title', 'status', 'estimatedHours', 'dueDate'];
const PAGE_SIZE = 50;
const GUID_PATTERN = /^[0-9a-f]{8}-[0-9a-f]{4}-[1-8][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i;

interface TaskFilterForm {
    status: string;
    assigneeId: string;
    projectId: string;
}

/** Displays the server-backed task grid, with filters and paging encoded in the URL. */
export function TasksPage() {
    const [selectedView, setSelectedView] = useState<'grid' | 'kanban'>('grid');
    const [searchParams, setSearchParams] = useSearchParams();
    const projectsQuery = useProjects();
    const statusValue = searchParams.get('status');
    const assigneeValue = searchParams.get('assigneeId');
    const projectValue = searchParams.get('projectId');
    const status = isTaskStatus(statusValue) ? statusValue : undefined;
    const assigneeId = isGuid(assigneeValue) ? assigneeValue : undefined;
    const projectId = isGuid(projectValue) ? projectValue : undefined;
    const page = parsePositiveInteger(searchParams.get('page'), 1);
    const requestedPageSize = parsePositiveInteger(searchParams.get('pageSize'), PAGE_SIZE);
    const pageSize = Math.min(requestedPageSize, PAGE_SIZE);
    const sortByValue = searchParams.get('sortBy');
    const sortBy = isSortField(sortByValue) ? sortByValue : 'title';
    const directionValue = searchParams.get('sortDirection');
    const sortDirection: SortDirection = directionValue?.toLowerCase() === 'desc' ? 'desc' : 'asc';
    const filters: TaskListFilters = {
        status,
        assigneeId,
        projectId,
        page,
        pageSize,
        sortBy,
        sortDirection,
    };
    const tasksQuery = useTasks(filters, selectedView === 'grid');
    const [filterForm, setFilterForm] = useState<TaskFilterForm>(() => ({
        status: status ?? '',
        assigneeId: assigneeId ?? '',
        projectId: projectId ?? '',
    }));

    useEffect(() => {
        const normalized = new URLSearchParams(searchParams);
        let changed = false;

        if (statusValue !== null && status === undefined) {
            normalized.delete('status');
            changed = true;
        }
        if (assigneeValue !== null && assigneeId === undefined) {
            normalized.delete('assigneeId');
            changed = true;
        }
        if (projectValue !== null && projectId === undefined) {
            normalized.delete('projectId');
            changed = true;
        }
        if (searchParams.has('page') && parsePositiveInteger(searchParams.get('page'), 0) === 0) {
            normalized.delete('page');
            changed = true;
        }
        if (searchParams.has('pageSize')) {
            const rawPageSize = parsePositiveInteger(searchParams.get('pageSize'), 0);
            if (rawPageSize === 0) {
                normalized.delete('pageSize');
                changed = true;
            } else if (rawPageSize > PAGE_SIZE) {
                normalized.set('pageSize', String(PAGE_SIZE));
                changed = true;
            }
        }
        if (sortByValue !== null && !isSortField(sortByValue)) {
            normalized.delete('sortBy');
            changed = true;
        }
        if (directionValue !== null && !['asc', 'desc'].includes(directionValue.toLowerCase())) {
            normalized.delete('sortDirection');
            changed = true;
        }

        if (changed) {
            setSearchParams(normalized, { replace: true });
        }
    }, [
        assigneeId,
        assigneeValue,
        directionValue,
        projectId,
        projectValue,
        searchParams,
        setSearchParams,
        sortByValue,
        status,
        statusValue,
    ]);

    useEffect(() => {
        setFilterForm({
            status: status ?? '',
            assigneeId: assigneeId ?? '',
            projectId: projectId ?? '',
        });
    }, [status, assigneeId, projectId]);

    function applyFilters(event: React.FormEvent<HTMLFormElement>): void {
        event.preventDefault();
        const next = new URLSearchParams(searchParams);
        setOptionalParam(next, 'status', filterForm.status);
        setOptionalParam(next, 'assigneeId', filterForm.assigneeId);
        setOptionalParam(next, 'projectId', filterForm.projectId);
        next.set('page', '1');
        setSearchParams(next);
    }

    function clearFilters(): void {
        const next = new URLSearchParams(searchParams);
        next.delete('status');
        next.delete('assigneeId');
        next.delete('projectId');
        next.set('page', '1');
        setSearchParams(next);
        setFilterForm({ status: '', assigneeId: '', projectId: '' });
    }

    function updateSorting(nextSortBy: TaskSortField, nextDirection: SortDirection): void {
        const next = new URLSearchParams(searchParams);
        next.set('sortBy', nextSortBy);
        next.set('sortDirection', nextDirection);
        next.set('page', '1');
        setSearchParams(next);
    }

    function updatePage(nextPage: number): void {
        const next = new URLSearchParams(searchParams);
        next.set('page', String(Math.max(nextPage, 1)));
        next.set('pageSize', String(PAGE_SIZE));
        setSearchParams(next);
    }

    const totalCount = tasksQuery.data?.totalCount ?? 0;
    const totalPages = Math.max(Math.ceil(totalCount / pageSize), 1);

    return (
        <main className="tasks-page">
            <header className="tasks-page-header">
                <div>
                    <h1>Tareas</h1>
                    {selectedView === 'grid' && <p>{totalCount} tareas</p>}
                </div>
                <div className="tasks-view-switch" role="group" aria-label="Vista de tareas">
                    <button
                        type="button"
                        aria-pressed={selectedView === 'grid'}
                        onClick={() => setSelectedView('grid')}
                    >
                        Grid
                    </button>
                    <button
                        type="button"
                        aria-pressed={selectedView === 'kanban'}
                        onClick={() => setSelectedView('kanban')}
                    >
                        Kanban
                    </button>
                </div>
            </header>

            {selectedView === 'grid' ? (
                <>
                    <form className="tasks-filter-form" onSubmit={applyFilters}>
                        <label className="tasks-filter-field">
                            Estado
                            <select
                                value={filterForm.status}
                                onChange={event => setFilterForm(current => ({ ...current, status: event.target.value }))}
                            >
                                <option value="">Activas asignadas a mí</option>
                                {TASK_STATUSES.map(taskStatus => (
                                    <option key={taskStatus} value={taskStatus}>{formatStatus(taskStatus)}</option>
                                ))}
                            </select>
                        </label>
                        <div className="tasks-filter-field assignee">
                            <AssigneeFilter
                                selectedId={filterForm.assigneeId || null}
                                onSelectionChange={userId => setFilterForm(current => ({
                                    ...current,
                                    assigneeId: userId ?? '',
                                }))}
                            />
                        </div>
                        <label className="tasks-filter-field">
                            Proyecto
                            <select
                                value={filterForm.projectId}
                                onChange={event => setFilterForm(current => ({ ...current, projectId: event.target.value }))}
                                disabled={projectsQuery.isPending || projectsQuery.isError}
                            >
                                <option value="">Todos los proyectos</option>
                                {projectsQuery.data?.map(project => (
                                    <option key={project.id} value={project.id}>{project.name}</option>
                                ))}
                            </select>
                        </label>
                        <button className="tasks-filter-button" type="submit">Aplicar filtros</button>
                        <button className="tasks-filter-button secondary" type="button" onClick={clearFilters}>
                            Limpiar
                        </button>
                    </form>

                    {projectsQuery.isError && (
                        <div className="tasks-feedback error tasks-project-error" role="alert">
                            No se pudieron cargar los proyectos.
                            <button type="button" onClick={() => void projectsQuery.refetch()}>Reintentar</button>
                        </div>
                    )}

                    {tasksQuery.isPending ? (
                        <div className="tasks-feedback" role="status">Cargando tareas...</div>
                    ) : tasksQuery.isError ? (
                        <div className="tasks-feedback error" role="alert">
                            <span>{tasksQuery.error instanceof Error ? tasksQuery.error.message : 'No se pudieron cargar las tareas.'}</span>
                            <button type="button" onClick={() => void tasksQuery.refetch()}>Reintentar</button>
                        </div>
                    ) : (
                        <>
                            <TaskDataGrid
                                items={tasksQuery.data.items}
                                sortBy={sortBy}
                                sortDirection={sortDirection}
                                onSortChange={updateSorting}
                            />
                            <nav className="tasks-pagination" aria-label="Paginación de tareas">
                                <button
                                    type="button"
                                    aria-label="Página anterior"
                                    disabled={page <= 1}
                                    onClick={() => updatePage(page - 1)}
                                >
                                    Anterior
                                </button>
                                <span>Página {page} de {totalPages}</span>
                                <button
                                    type="button"
                                    aria-label="Página siguiente"
                                    disabled={page >= totalPages}
                                    onClick={() => updatePage(page + 1)}
                                >
                                    Siguiente
                                </button>
                            </nav>
                        </>
                    )}
                </>
            ) : (
                <TaskKanbanBoard />
            )}
        </main>
    );
}

function setOptionalParam(params: URLSearchParams, name: string, value: string): void {
    if (value.trim() === '') {
        params.delete(name);
    } else {
        params.set(name, value.trim());
    }
}

function parsePositiveInteger(value: string | null, fallback: number): number {
    if (value === null || !/^\d+$/.test(value)) {
        return fallback;
    }

    const parsed = Number(value);
    return Number.isSafeInteger(parsed) && parsed > 0 ? parsed : fallback;
}

function isTaskStatus(value: string | null): value is TaskStatus {
    return value !== null && TASK_STATUSES.includes(value as TaskStatus);
}

function isSortField(value: string | null): value is TaskSortField {
    return value !== null && TASK_SORT_FIELDS.includes(value as TaskSortField);
}

function isGuid(value: string | null): value is string {
    return value !== null && GUID_PATTERN.test(value);
}

function formatStatus(status: TaskStatus): string {
    const labels: Record<TaskStatus, string> = {
        ToDo: 'Pendiente',
        InProgress: 'En curso',
        InReview: 'En revisión',
        Done: 'Completada',
        Blocked: 'Bloqueada',
    };

    return labels[status];
}