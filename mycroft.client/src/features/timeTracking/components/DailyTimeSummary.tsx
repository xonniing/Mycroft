import type { DailyTimeSummary as DailyTimeSummaryDto } from '../types/timeEntry';

interface DailyTimeSummaryProps {
    summary: DailyTimeSummaryDto;
    timeZoneId: string;
}

/** Displays the daily aggregate and its individual time entries in server-local time. */
export function DailyTimeSummary({ summary, timeZoneId }: DailyTimeSummaryProps) {
    const isWithinThreshold = summary.totalMinutes <= 8 * 60;

    return (
        <section className="daily-summary" aria-labelledby="daily-summary-title">
            <header className="daily-summary__header">
                <div>
                    <p className="time-tracking-eyebrow">RESUMEN DIARIO</p>
                    <h2 id="daily-summary-title">{formatMinutes(summary.totalMinutes)}</h2>
                </div>
                <span className={`daily-summary__status ${isWithinThreshold ? 'daily-summary__status--green' : 'daily-summary__status--orange'}`}>
                    {isWithinThreshold ? 'Hasta 8 h' : 'Más de 8 h'}
                </span>
            </header>

            {summary.absence && (
                <p className="daily-summary__absence" role="status">
                    Día justificado · {summary.absence.absenceType === 'Vacation' ? 'Vacaciones' : 'Baja médica'}
                </p>
            )}

            {summary.entries.length === 0 ? (
                <p className="daily-summary__empty">No hay imputaciones para este día.</p>
            ) : (
                <ul className="daily-summary__entries">
                    {summary.entries.map(entry => (
                        <li key={entry.id} className="daily-summary__entry">
                            <span className="daily-summary__entry-time">
                                {formatServerTime(entry.startTime, timeZoneId)}–{formatServerTime(entry.endTime, timeZoneId)}
                            </span>
                            <span className="daily-summary__entry-task">{entry.taskTitle}</span>
                        </li>
                    ))}
                </ul>
            )}
        </section>
    );
}

function formatMinutes(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;
    return `${hours} h ${String(remainingMinutes).padStart(2, '0')} min`;
}

function formatServerTime(value: string, timeZoneId: string): string {
    return new Intl.DateTimeFormat('es', {
        timeZone: timeZoneId,
        hour: '2-digit',
        minute: '2-digit',
        hourCycle: 'h23',
    }).format(new Date(value));
}