export interface DashboardSummaryResponse {
    pendingTasksCount: number;
    blockedTasksCount: number;
}

export type ActivityFeedAction =
    | 'TaskCreated'
    | 'TaskAssigned'
    | 'TaskStatusChanged'
    | 'TaskUpdated'
    | 'CommentCreated'
    | 'TaskSoftDeleted';

export type TaskStatus = 'ToDo' | 'InProgress' | 'InReview' | 'Done' | 'Blocked';

export interface ActivityFieldChange {
    field: string;
    previousValue: string | number | null;
    newValue: string | number | null;
}

export interface ActivityItemResponse {
    actorUserId: string;
    actorName: string;
    action: ActivityFeedAction;
    taskId: string;
    taskTitle: string;
    createdAt: string;
    previousStatus: TaskStatus | null;
    newStatus: TaskStatus | null;
    changes?: ActivityFieldChange[] | null;
}