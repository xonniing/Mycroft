import type { TaskStatus } from '../../tasks/types/taskDto';

export interface CalendarTask {
    id: string;
    title: string;
    status: TaskStatus;
    dueDate: string;
    updatedAt: string | null;
    canReschedule: boolean;
}

export interface CalendarTaskFilters {
    status?: TaskStatus;
    assigneeId?: string;
    projectId?: string;
}

export interface CalendarDateRange {
    startDate: string;
    endDate: string;
}