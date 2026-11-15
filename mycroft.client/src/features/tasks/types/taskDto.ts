export type TaskStatus = 'ToDo' | 'InProgress' | 'InReview' | 'Done' | 'Blocked';

export const TASK_STATUSES: TaskStatus[] = ['ToDo', 'InProgress', 'InReview', 'Done', 'Blocked'];

export type TaskSortField = 'title' | 'status' | 'estimatedHours' | 'dueDate';

export type SortDirection = 'asc' | 'desc';

export interface TaskListItem {
    id: string;
    title: string;
    status: TaskStatus;
    estimatedHours: number;
    dueDate: string | null;
    createdAt: string;
}

export interface TaskListResponse {
    items: TaskListItem[];
    page: number;
    pageSize: number;
    totalCount: number;
}

export type { ProjectDto } from '../../projects/types/projectDto';

export interface TaskListFilters {
    status?: TaskStatus;
    assigneeId?: string;
    projectId?: string;
    page?: number;
    pageSize?: number;
    sortBy?: TaskSortField;
    sortDirection?: SortDirection;
}

export interface CreateTaskRequest {
    title: string;
    description: string;
    estimatedHours: number;
    projectId: string;
    status: TaskStatus;
    reason: string | null;
    dueDate: string | null;
}

export interface TaskForEditResponse {
    title: string;
    description: string | null;
    estimatedHours: number;
    projectId: string;
    status: TaskStatus;
    reason?: string;
    dueDate: string | null;
    updatedAt: string | null;
    canEditDueDate: boolean;
}

export interface UpdateTaskRequest {
    title: string;
    description: string;
    estimatedHours: number;
    projectId: string;
    status: TaskStatus;
    reason: string | null;
    dueDate: string | null;
    expectedUpdatedAt: string | null;
}

export interface RescheduleTaskDueDateRequest {
    dueDate: string;
    expectedUpdatedAt: string | null;
}

export interface TaskFieldChange {
    field: string;
    previousValue: string | number | null;
    newValue: string | number | null;
}

export interface ChangeTaskStatusRequest {
    newStatus: TaskStatus;
    comment: string | null;
}