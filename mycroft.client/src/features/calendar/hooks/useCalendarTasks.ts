import { useQuery } from '@tanstack/react-query';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { getCalendarTasks } from '../services/calendarApi';
import type { CalendarDateRange, CalendarTaskFilters } from '../types/calendarTask';

/** Loads calendar tasks for the current session, interval, and explicit filters. */
export function useCalendarTasks(range: CalendarDateRange, filters: CalendarTaskFilters) {
    const { accessToken } = useAuthSession();

    return useQuery({
        queryKey: [
            'calendar-tasks',
            accessToken,
            range.startDate,
            range.endDate,
            filters.status ?? null,
            filters.assigneeId ?? null,
            filters.projectId ?? null,
        ],
        queryFn: ({ signal }) => {
            if (accessToken === null) {
                throw new Error('Se requiere una sesión para cargar el calendario.');
            }

            return getCalendarTasks(accessToken, range, filters, signal);
        },
        enabled: accessToken !== null,
    });
}