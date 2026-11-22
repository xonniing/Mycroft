export type AbsenceType = 'Vacation' | 'SickLeave';
export type TrackingTaskStatus = 'ToDo' | 'InProgress' | 'InReview' | 'Blocked';

export interface TimeContext {
    timeZoneId: string;
    serverNowUtc: string;
}

export interface TrackingTask {
    id: string;
    title: string;
    status: TrackingTaskStatus;
}

export interface CreateTimeEntryRequest {
    taskId: string;
    startTime: string;
    endTime: string;
}

export interface TimeEntry {
    id: string;
    taskId: string;
    startTime: string;
    endTime: string;
    durationMinutes: number;
    createdAt: string;
}

export interface UserAbsence {
    id: string;
    startDate: string;
    endDate: string;
    absenceType: AbsenceType;
    createdAt: string;
}

export interface CreateUserAbsenceRequest {
    startDate: string;
    endDate: string;
    absenceType: AbsenceType;
}

export interface DailyTimeEntry {
    id: string;
    taskId: string;
    taskTitle: string;
    startTime: string;
    endTime: string;
}

export interface DailyTimeSummary {
    localDate: string;
    totalMinutes: number;
    isJustified: boolean;
    absence: UserAbsence | null;
    entries: DailyTimeEntry[];
}

export interface MonthlyTimeSummary {
    localDate: string;
    totalMinutes: number;
    isJustified: boolean;
}