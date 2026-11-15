import type { TaskStatus } from './taskDto';

export type TaskHistoryAction =
    | 'TaskCreated'
    | 'TaskStatusChanged'
    | 'TaskUpdated'
    | 'TaskAssigned'
    | 'CommentCreated'
    | 'TaskSoftDeleted';

export interface TaskFieldChange {
    field: string;
    previousValue: string | number | null;
    newValue: string | number | null;
}

interface TaskHistoryEventBase {
    actorUserId: string;
    actorName: string;
    taskId: string;
    taskTitle: string;
    createdAt: string;
    changes?: TaskFieldChange[] | null;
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

export interface TaskUpdatedHistoryEvent extends TaskHistoryEventBase {
    action: 'TaskUpdated';
    previousStatus: null;
    newStatus: null;
    reason: null;
    changes: TaskFieldChange[];
}

export interface OtherTaskHistoryEvent extends TaskHistoryEventBase {
    action: Exclude<TaskHistoryAction, 'TaskStatusChanged' | 'TaskCreated' | 'TaskUpdated'>;
    previousStatus: null;
    newStatus: null;
    reason: null;
}

export type TaskHistoryEvent =
    | TaskStatusHistoryEvent
    | TaskCreatedHistoryEvent
    | TaskUpdatedHistoryEvent
    | OtherTaskHistoryEvent;