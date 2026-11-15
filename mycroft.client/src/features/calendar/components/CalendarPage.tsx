import { useRef, useState, type FormEvent } from 'react';
import FullCalendar from '@fullcalendar/react';
import type { DatesSetArg, EventClickArg, EventContentArg, EventDropArg } from '@fullcalendar/core';
import dayGridPlugin from '@fullcalendar/daygrid';
import interactionPlugin from '@fullcalendar/interaction';
import timeGridPlugin from '@fullcalendar/timegrid';
import esLocale from '@fullcalendar/core/locales/es';
import { AssigneeFilter } from '../../tasks/components/AssigneeFilter';
import { TASK_STATUSES, type TaskStatus } from '../../tasks/types/taskDto';
import { useProjects } from '../../tasks/hooks/useProjects';
import { useCalendarTasks } from '../hooks/useCalendarTasks';
import { useRescheduleTask } from '../hooks/useRescheduleTask';
import type { CalendarDateRange, CalendarTask, CalendarTaskFilters } from '../types/calendarTask';
import { TasksApiError } from '../../tasks/services/tasksApi';
import { TaskEditModal } from '../../tasks/components/TaskEditModal';
import './CalendarPage.css';

const STATUS_LABELS: Record<TaskStatus, string> = {
    ToDo: 'Por hacer',
    InProgress: 'En curso',
    InReview: 'En revisión',
    Done: 'Completada',
    Blocked: 'Bloqueada',
};

interface CalendarFilterForm {
    status: string;
    assigneeId: string;
    projectId: string;
}

/** Displays authenticated tasks in local weekly and monthly calendar views. */
export function CalendarPage() {
    const calendarRef = useRef<FullCalendar>(null);
    const projectsQuery = useProjects();
    const rescheduleTask = useRescheduleTask();
    const [range, setRange] = useState<CalendarDateRange>(() => getCurrentWeekRange());
    const [filters, setFilters] = useState<CalendarTaskFilters>({});
    const [filterForm, setFilterForm] = useState<CalendarFilterForm>({
        status: '',
        assigneeId: '',
        projectId: '',
    });
    const [mutationMessage, setMutationMessage] = useState<string | null>(null);
    const [selectedTaskId, setSelectedTaskId] = useState<string | null>(null);
    const tasksQuery = useCalendarTasks(range, filters);
    const tasks = tasksQuery.data ?? [];

    function applyFilters(event: FormEvent<HTMLFormElement>): void {
        event.preventDefault();
        setFilters({
            status: isTaskStatus(filterForm.status) ? filterForm.status : undefined,
            assigneeId: filterForm.assigneeId || undefined,
            projectId: filterForm.projectId || undefined,
        });
    }

    function clearFilters(): void {
        setFilters({});
        setFilterForm({ status: '', assigneeId: '', projectId: '' });
    }

    function showMyWeek(): void {
        const calendar = calendarRef.current?.getApi();
        if (calendar === undefined) return;

        calendar.gotoDate(new Date());
        calendar.changeView('timeGridWeek');
    }

    function handleDatesSet(dates: DatesSetArg): void {
        const lastVisibleDate = new Date(dates.end);
        lastVisibleDate.setDate(lastVisibleDate.getDate() - 1);
        setRange({
            startDate: formatLocalDate(dates.start),
            endDate: formatLocalDate(lastVisibleDate),
        });
    }

    function handleEventClick(eventInfo: EventClickArg): void {
        setSelectedTaskId(eventInfo.event.id);
    }

    async function handleEventDrop(eventInfo: EventDropArg): Promise<void> {
        const { event } = eventInfo;
        const targetDate = event.start === null ? null : formatLocalDate(event.start);
        const canReschedule = event.extendedProps.canReschedule === true;
        const updatedAt = event.extendedProps.updatedAt;

        if (targetDate === null || !canReschedule) {
            eventInfo.revert();
            return;
        }

        setMutationMessage(null);
        try {
            await rescheduleTask.mutateAsync({
                taskId: event.id,
                targetDate,
                dueDateRequest: {
                    dueDate: `${targetDate}T00:00:00`,
                    expectedUpdatedAt: typeof updatedAt === 'string' ? updatedAt : null,
                },
            });
        } catch (error: unknown) {
            eventInfo.revert();
            if (error instanceof TasksApiError && error.statusCode === 409) {
                setMutationMessage('La tarea cambió desde que se cargó. Recarga el calendario antes de volver a intentarlo.');
            } else {
                setMutationMessage(error instanceof TasksApiError && error.statusCode === 403
                    ? 'No tienes permiso para reprogramar esta tarea.'
                    : 'Error al guardar');
            }
        }
    }

    return (
        <section className="calendar-page">
            <header className="calendar-page__header">
                <div>
                    <p className="calendar-page__eyebrow">PLANIFICACIÓN</p>
                    <h1>Calendario</h1>
                    <p className="calendar-page__summary">
                        {tasksQuery.isError
                            ? 'No se pudieron cargar las tareas.'
                            : `${tasks.length} tareas en el periodo`}
                    </p>
                </div>
            </header>

            <form className="calendar-filters" onSubmit={applyFilters}>
                <label className="calendar-filters__field">
                    Estado
                    <select
                        value={filterForm.status}
                        onChange={event => setFilterForm(current => ({ ...current, status: event.target.value }))}
                    >
                        <option key="all-statuses" value="">Todos los estados</option>
                        {TASK_STATUSES.map(status => (
                            <option key={status} value={status}>{STATUS_LABELS[status]}</option>
                        ))}
                    </select>
                </label>
                <div className="calendar-filters__assignee">
                    <AssigneeFilter
                        selectedId={filterForm.assigneeId || null}
                        onSelectionChange={assigneeId => setFilterForm(current => ({
                            ...current,
                            assigneeId: assigneeId ?? '',
                        }))}
                    />
                </div>
                <label className="calendar-filters__field">
                    Proyecto
                    <select
                        value={filterForm.projectId}
                        onChange={event => setFilterForm(current => ({ ...current, projectId: event.target.value }))}
                        disabled={projectsQuery.isPending || projectsQuery.isError}
                    >
                        <option key="all-projects" value="">Todos los proyectos</option>
                        {projectsQuery.data?.map(project => (
                            <option key={project.id} value={project.id}>{project.name}</option>
                        ))}
                    </select>
                </label>
                <button className="calendar-filters__button" type="submit">Aplicar filtros</button>
                <button className="calendar-filters__button calendar-filters__button--secondary" type="button" onClick={clearFilters}>
                    Limpiar
                </button>
            </form>

            {projectsQuery.isError && (
                <p className="calendar-feedback calendar-feedback--error" role="alert">
                    No se pudieron cargar los proyectos para filtrar.
                    <button type="button" onClick={() => void projectsQuery.refetch()}>Reintentar</button>
                </p>
            )}
            {tasksQuery.isError && (
                <p className="calendar-feedback calendar-feedback--error" role="alert">
                    {tasksQuery.error instanceof Error
                        ? tasksQuery.error.message
                        : 'No se pudieron cargar las tareas del calendario.'}
                    <button type="button" onClick={() => void tasksQuery.refetch()}>Reintentar</button>
                </p>
            )}
            {tasksQuery.isPending && (
                <p className="calendar-feedback" role="status">Cargando calendario...</p>
            )}
            {mutationMessage && (
                <p className="calendar-feedback calendar-feedback--error" role="alert">{mutationMessage}</p>
            )}

            <section className="calendar-surface" aria-label="Tareas por fecha de vencimiento">
                <FullCalendar
                    ref={calendarRef}
                    plugins={[dayGridPlugin, timeGridPlugin, interactionPlugin]}
                    initialView="timeGridWeek"
                    initialDate={new Date()}
                    firstDay={1}
                    locale={esLocale}
                    height="auto"
                    headerToolbar={{
                        left: 'prev,next today myWeek',
                        center: 'title',
                        right: 'timeGridWeek,dayGridMonth',
                    }}
                    buttonText={{ today: 'Hoy', week: 'Semana', month: 'Mes' }}
                    customButtons={{ myWeek: { text: 'Mi Semana', click: showMyWeek } }}
                    datesSet={handleDatesSet}
                    events={tasks.map(toCalendarEvent)}
                    editable={!rescheduleTask.isPending}
                    eventDrop={handleEventDrop}
                    eventClick={handleEventClick}
                    eventContent={renderCalendarEvent}
                    dayMaxEvents
                    nowIndicator
                    allDaySlot
                    displayEventTime={false}
                    eventClassNames={arg => [
                        `calendar-event--${arg.event.extendedProps.status}`,
                        arg.event.extendedProps.canReschedule === true
                            ? 'calendar-event--reschedulable'
                            : 'calendar-event--read-only',
                    ]}
                />
            </section>
            {selectedTaskId !== null && (
                <TaskEditModal
                    taskId={selectedTaskId}
                    onClose={() => setSelectedTaskId(null)}
                />
            )}
        </section>
    );
}

function toCalendarEvent(task: CalendarTask) {
    return {
        id: task.id,
        title: task.title,
        start: task.dueDate.slice(0, 10),
        allDay: true,
        editable: task.canReschedule,
        extendedProps: {
            status: task.status,
            canReschedule: task.canReschedule,
            updatedAt: task.updatedAt,
        },
    };
}

function renderCalendarEvent(eventInfo: EventContentArg) {
    const status = isTaskStatus(eventInfo.event.extendedProps.status)
        ? eventInfo.event.extendedProps.status
        : 'ToDo';

    return (
        <div className="calendar-event-content">
            <span className="calendar-event-content__status">{STATUS_LABELS[status]}</span>
            <span className="calendar-event-content__title">{eventInfo.event.title}</span>
        </div>
    );
}

function getCurrentWeekRange(): CalendarDateRange {
    const today = new Date();
    const start = new Date(today.getFullYear(), today.getMonth(), today.getDate());
    start.setDate(start.getDate() - ((start.getDay() + 6) % 7));
    const end = new Date(start);
    end.setDate(end.getDate() + 6);
    return { startDate: formatLocalDate(start), endDate: formatLocalDate(end) };
}

function formatLocalDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

function isTaskStatus(value: unknown): value is TaskStatus {
    return typeof value === 'string' && TASK_STATUSES.includes(value as TaskStatus);
}