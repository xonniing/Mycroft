import type { ReactNode } from 'react';
import type { DatesSetArg, EventApi, EventClickArg, EventContentArg, EventDropArg } from '@fullcalendar/core';
import { act, render, screen, within } from '@testing-library/react';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { TasksApiError } from '../../tasks/services/tasksApi';
import type { CalendarTask } from '../types/calendarTask';
import { CalendarPage } from './CalendarPage';

const mocks = vi.hoisted(() => ({
    useCalendarTasks: vi.fn(),
    useProjects: vi.fn(),
    useRescheduleTask: vi.fn(),
    calendarProps: null as unknown,
}));

vi.mock('@fullcalendar/react', () => ({
    default: (props: unknown) => {
        mocks.calendarProps = props;
        return <div data-testid="fullcalendar" />;
    },
}));
vi.mock('@fullcalendar/daygrid', () => ({ default: {} }));
vi.mock('@fullcalendar/interaction', () => ({ default: {} }));
vi.mock('@fullcalendar/timegrid', () => ({ default: {} }));
vi.mock('@fullcalendar/core/locales/es', () => ({ default: {} }));
vi.mock('../../tasks/components/AssigneeFilter', () => ({
    AssigneeFilter: () => <label>Persona asignada</label>,
}));
vi.mock('../../tasks/hooks/useProjects', () => ({ useProjects: mocks.useProjects }));
vi.mock('../hooks/useCalendarTasks', () => ({ useCalendarTasks: mocks.useCalendarTasks }));
vi.mock('../hooks/useRescheduleTask', () => ({ useRescheduleTask: mocks.useRescheduleTask }));
vi.mock('../../tasks/components/TaskEditModal', () => ({
    TaskEditModal: ({ taskId }: { taskId: string }) => <div role="dialog">Edición {taskId}</div>,
}));

const calendarTask: CalendarTask = {
    id: '55555555-5555-4555-8555-555555555555',
    title: 'Revisar el informe',
    status: 'InProgress',
    dueDate: '2026-11-18T16:45:00',
    updatedAt: '2026-11-14T12:00:00Z',
    canReschedule: true,
};

describe('CalendarPage', () => {
    afterEach(() => vi.useRealTimers());

    beforeEach(() => {
        mocks.calendarProps = null;
        mocks.useCalendarTasks.mockReturnValue({
            data: [calendarTask],
            error: null,
            isError: false,
            isPending: false,
            refetch: vi.fn(),
        });
        mocks.useProjects.mockReturnValue({ data: [], isError: false, isPending: false, refetch: vi.fn() });
        mocks.useRescheduleTask.mockReturnValue({
            isPending: false,
            mutateAsync: vi.fn().mockResolvedValue(undefined),
        });
    });

    it('starts on the local Monday-based week and maps due date, title, status, and month/week views', () => {
        render(<CalendarPage />);

        const props = getCalendarProps();
        const statusFilter = screen.getByRole('combobox', { name: 'Estado' });
        expect(within(statusFilter).getByRole('option', { name: 'Pendiente' })).toHaveValue('ToDo');
        expect(within(statusFilter).getByRole('option', { name: 'En curso' })).toHaveValue('InProgress');
        expect(within(statusFilter).getByRole('option', { name: 'En revisión' })).toHaveValue('InReview');
        expect(within(statusFilter).getByRole('option', { name: 'Completada' })).toHaveValue('Done');
        expect(within(statusFilter).getByRole('option', { name: 'Bloqueada' })).toHaveValue('Blocked');
        expect(props.initialView).toBe('timeGridWeek');
        expect(props.firstDay).toBe(1);
        expect(props.headerToolbar.right).toContain('timeGridWeek');
        expect(props.headerToolbar.right).toContain('dayGridMonth');
        expect(props.buttonText.week).toBe('Semana');
        expect(props.buttonText.month).toBe('Mes');
        expect(props.events).toContainEqual(expect.objectContaining({
            id: calendarTask.id,
            title: calendarTask.title,
            start: '2026-11-18',
            allDay: true,
            editable: true,
        }));

        const eventContent = props.eventContent({
            event: { title: calendarTask.title, extendedProps: { status: 'ToDo' } } as unknown as EventApi,
        } as EventContentArg);
        const eventView = render(eventContent as ReactNode);
        expect(within(eventView.container).getByText('Pendiente')).toBeInTheDocument();
        expect(within(eventView.container).getByText(calendarTask.title)).toBeInTheDocument();
        expect(props.eventClassNames({
            event: { extendedProps: { status: calendarTask.status, canReschedule: true } } as unknown as EventApi,
        } as EventContentArg)).toContain('calendar-event--InProgress');
    });

    it('uses the visible local date range reported by FullCalendar', () => {
        vi.useFakeTimers();
        vi.setSystemTime(new Date(2026, 10, 18, 12));
        render(<CalendarPage />);

        expect(mocks.useCalendarTasks).toHaveBeenLastCalledWith(
            { startDate: '2026-11-16', endDate: '2026-11-22' },
            {},
        );
        const datesSet = getCalendarProps().datesSet;

        act(() => datesSet({
            start: new Date(2026, 11, 1),
            end: new Date(2027, 0, 1),
        } as DatesSetArg));

        expect(mocks.useCalendarTasks).toHaveBeenLastCalledWith(
            { startDate: '2026-12-01', endDate: '2026-12-31' },
            {},
        );
    });

    it('keeps the calendar empty when there are no tasks or loading fails', () => {
        mocks.useCalendarTasks.mockReturnValue({
            data: [], error: null, isError: false, isPending: false, refetch: vi.fn(),
        });
        const { rerender } = render(<CalendarPage />);
        expect(getCalendarProps().events).toEqual([]);

        mocks.useCalendarTasks.mockReturnValue({
            data: undefined,
            error: new Error('Calendar unavailable'),
            isError: true,
            isPending: false,
            refetch: vi.fn(),
        });
        rerender(<CalendarPage />);

        expect(screen.getByRole('alert')).toHaveTextContent('Calendar unavailable');
        expect(getCalendarProps().events).toEqual([]);
    });

    it('reschedules an authorized drop and allows opening the edit modal from an event', async () => {
        const mutateAsync = vi.fn().mockResolvedValue(undefined);
        mocks.useRescheduleTask.mockReturnValue({ isPending: false, mutateAsync });
        render(<CalendarPage />);
        const props = getCalendarProps();
        const revert = vi.fn();

        await act(async () => props.eventDrop({
            event: {
                id: calendarTask.id,
                start: new Date(2026, 10, 20),
                extendedProps: { canReschedule: true, updatedAt: calendarTask.updatedAt },
            } as unknown as EventApi,
            revert,
        } as unknown as EventDropArg));

        expect(mutateAsync).toHaveBeenCalledWith({
            taskId: calendarTask.id,
            targetDate: '2026-11-20',
            dueDateRequest: {
                dueDate: '2026-11-20T00:00:00',
                expectedUpdatedAt: calendarTask.updatedAt,
            },
        });
        expect(revert).not.toHaveBeenCalled();

        act(() => props.eventClick({ event: { id: calendarTask.id } as EventApi } as EventClickArg));
        expect(await screen.findByRole('dialog')).toHaveTextContent(calendarTask.id);
    });

    it('blocks dragging for a non-authorized task and reverts its attempted drop', async () => {
        const mutateAsync = vi.fn();
        mocks.useCalendarTasks.mockReturnValue({
            data: [{ ...calendarTask, canReschedule: false }],
            error: null,
            isError: false,
            isPending: false,
            refetch: vi.fn(),
        });
        mocks.useRescheduleTask.mockReturnValue({ isPending: false, mutateAsync });
        render(<CalendarPage />);
        const props = getCalendarProps();
        const revert = vi.fn();

        expect(props.events[0].editable).toBe(false);
        await act(async () => props.eventDrop({
            event: {
                id: calendarTask.id,
                start: new Date(2026, 10, 20),
                extendedProps: { canReschedule: false, updatedAt: calendarTask.updatedAt },
            } as unknown as EventApi,
            revert,
        } as unknown as EventDropArg));

        expect(revert).toHaveBeenCalledOnce();
        expect(mutateAsync).not.toHaveBeenCalled();
    });

    it('reverts a failed drop and shows the conflict reload message', async () => {
        const mutateAsync = vi.fn().mockRejectedValue(new TasksApiError(409, 'Conflict'));
        mocks.useRescheduleTask.mockReturnValue({ isPending: false, mutateAsync });
        render(<CalendarPage />);
        const revert = vi.fn();

        await act(async () => getCalendarProps().eventDrop({
            event: {
                id: calendarTask.id,
                start: new Date(2026, 10, 20),
                extendedProps: { canReschedule: true, updatedAt: calendarTask.updatedAt },
            } as unknown as EventApi,
            revert,
        } as unknown as EventDropArg));

        expect(revert).toHaveBeenCalledOnce();
        expect(screen.getByRole('alert')).toHaveTextContent('Recarga el calendario');
    });
});

interface CalendarEvent {
    id: string;
    title: string;
    start: string;
    allDay: boolean;
    editable: boolean;
    extendedProps: { status: string; canReschedule: boolean; updatedAt: string | null };
}

interface CalendarProps {
    initialView: string;
    firstDay: number;
    headerToolbar: { right: string };
    buttonText: { week: string; month: string };
    events: CalendarEvent[];
    eventContent: (arg: EventContentArg) => ReactNode;
    eventClassNames: (arg: EventContentArg) => string[];
    datesSet: (arg: DatesSetArg) => void;
    eventClick: (arg: EventClickArg) => void;
    eventDrop: (arg: EventDropArg) => Promise<void>;
}

function getCalendarProps(): CalendarProps {
    return mocks.calendarProps as CalendarProps;
}