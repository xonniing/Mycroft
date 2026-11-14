import type { TaskStatus } from './taskDto';

export type TaskHistoryAction =
    | 'TaskCreated'
    | 'TaskStatusChanged'
    | 'TaskAssigned'
    | 'CommentCreated'
    | 'TaskSoftDeleted';

interface TaskHistoryEventBase {
    actorUserId: string;
    actorName: string;
    taskId: string;
    taskTitle: string;
    createdAt: string;
}

export interface TaskStatusHistoryEvent extends TaskHistoryEventBase {
    action: 'TaskStatusChanged';
    previousStatus: TaskStatus;
    newStatus: TaskStatus;
    reason: string | null;
}

export interface TaskCreatedHistoryEvent extends TaskHistoryEventBase {
    action: 'TaskCreated';
    previousStatus: null;
    newStatus: TaskStatus | null;
    reason: string | null;
}

export interface OtherTaskHistoryEvent extends TaskHistoryEventBase {
    action: Exclude<TaskHistoryAction, 'TaskStatusChanged' | 'TaskCreated'>;
    previousStatus: null;
    newStatus: null;
    reason: null;
}

export type TaskHistoryEvent = TaskStatusHistoryEvent | TaskCreatedHistoryEvent | OtherTaskHistoryEvent;