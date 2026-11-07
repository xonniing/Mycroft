export interface DashboardSummaryResponse {
    pendingTasksCount: number;
    blockedTasksCount: number;
}

export type ActivityFeedAction =
    | 'TaskCreated'
    | 'TaskAssigned'
    | 'TaskStatusChanged'
    | 'CommentCreated'
    | 'TaskSoftDeleted';

export type TaskStatus = 'ToDo' | 'InProgress' | 'InReview' | 'Done' | 'Blocked';

export interface ActivityItemResponse {
    actorUserId: string;
    actorName: string;
    action: ActivityFeedAction;
    taskId: string;
    taskTitle: string;
    createdAt: string;
    previousStatus: TaskStatus | null;
    newStatus: TaskStatus | null;
}