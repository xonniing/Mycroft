import { useState } from 'react';
import { DailyTimeSummary } from './DailyTimeSummary';
import { TimeEntryForm } from './TimeEntryForm';
import { UserAbsenceForm } from './UserAbsenceForm';
import { useTimeTracking } from '../hooks/useTimeTracking';
import './TimeTrackingPage.css';

/** Provides authenticated time entry, daily summary, and absence workflows. */
export function TimeTrackingPage() {
    const [selectedDate, setSelectedDate] = useState('');
    const tracking = useTimeTracking(selectedDate);
    const timeContext = tracking.timeContextQuery.data;
    const serverToday = timeContext === undefined
        ? ''
        : formatDateInTimeZone(timeContext.serverNowUtc, timeContext.timeZoneId);
    const serverLocalNow = timeContext === undefined
        ? ''
        : formatDateTimeInTimeZone(timeContext.serverNowUtc, timeContext.timeZoneId);
    const displayedDate = selectedDate || serverToday;
    const summary = tracking.dailySummaryQuery.data;
    const isAbsent = summary?.isJustified === true;

    return (
        <section className="time-tracking-page" aria-labelledby="time-tracking-title">
            <header className="time-tracking-page__header">
                <div>
                    <p className="time-tracking-eyebrow">TIEMPO Y AUSENCIAS</p>
                    <h1 id="time-tracking-title">Control horario</h1>
                    <p className="time-tracking-page__lead">Imputaciones inmutables y resumen por día local.</p>
                </div>
                <label className="time-tracking-date">
                    Día
                    <input
                        aria-label="Día del resumen"
                        type="date"
                        value={displayedDate}
                        max={serverToday || undefined}
                        onChange={event => setSelectedDate(event.target.value)}
                        disabled={timeContext === undefined}
                    />
                </label>
            </header>

            {tracking.timeContextQuery.isError && (
                <p className="time-tracking-message time-tracking-message--error" role="alert">
                    {tracking.timeContextQuery.error.message}
                    <button type="button" onClick={() => void tracking.timeContextQuery.refetch()}>Reintentar</button>
                </p>
            )}
            {tracking.eligibleTasksQuery.isError && (
                <p className="time-tracking-message time-tracking-message--error" role="alert">
                    {tracking.eligibleTasksQuery.error.message}
                    <button type="button" onClick={() => void tracking.eligibleTasksQuery.refetch()}>Reintentar</button>
                </p>
            )}
            {tracking.dailySummaryQuery.isError && (
                <p className="time-tracking-message time-tracking-message--error" role="alert">
                    {tracking.dailySummaryQuery.error.message}
                    <button type="button" onClick={() => void tracking.dailySummaryQuery.refetch()}>Reintentar</button>
                </p>
            )}

            <div className="time-tracking-page__grid">
                <div className="time-tracking-page__forms">
                    <TimeEntryForm
                        tasks={tracking.eligibleTasksQuery.data ?? []}
                        timeZoneId={timeContext?.timeZoneId ?? '...'}
                        maxLocalDateTime={serverLocalNow}
                        disabled={timeContext === undefined || isAbsent || tracking.eligibleTasksQuery.isPending}
                        onSubmit={async request => {
                            await tracking.createTimeEntryMutation.mutateAsync(request);
                            setSelectedDate(request.startTime.slice(0, 10));
                        }}
                    />
                    {isAbsent && (
                        <p className="time-tracking-message time-tracking-message--warning" role="status">
                            Este día está cubierto por una ausencia y no admite imputaciones.
                        </p>
                    )}
                    <UserAbsenceForm
                        disabled={tracking.createAbsenceMutation.isPending || timeContext === undefined}
                        onSubmit={async request => {
                            await tracking.createAbsenceMutation.mutateAsync(request);
                            setSelectedDate(request.startDate);
                        }}
                    />
                </div>

                <div className="time-tracking-page__summary">
                    {tracking.dailySummaryQuery.isPending ? (
                        <p className="time-tracking-message" role="status">Cargando resumen…</p>
                    ) : summary && timeContext ? (
                        <DailyTimeSummary summary={summary} timeZoneId={timeContext.timeZoneId} />
                    ) : null}
                </div>
            </div>
        </section>
    );
}

function formatDateInTimeZone(utcValue: string, timeZoneId: string): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
        timeZone: timeZoneId,
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
    }).formatToParts(new Date(utcValue));
    const values = Object.fromEntries(parts.map(part => [part.type, part.value]));
    return `${values.year}-${values.month}-${values.day}`;
}

function formatDateTimeInTimeZone(utcValue: string, timeZoneId: string): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
        timeZone: timeZoneId,
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        hourCycle: 'h23',
    }).formatToParts(new Date(utcValue));
    const values = Object.fromEntries(parts.map(part => [part.type, part.value]));
    return `${values.year}-${values.month}-${values.day}T${values.hour}:${values.minute}`;
}