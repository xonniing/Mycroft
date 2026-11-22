import type { MonthlyTimeSummary } from '../types/timeEntry';

interface MonthlyTimeTrackingGridProps {
    month: string;
    currentMonth: string;
    today: string;
    summaries: MonthlyTimeSummary[];
    selectedDate: string;
    isPending: boolean;
    error: Error | null;
    onMonthChange: (month: string) => void;
    onSelectDate: (localDate: string) => void;
    onRetry: () => void;
}

const WEEKDAYS = [
    { short: 'Lun', full: 'Lunes' },
    { short: 'Mar', full: 'Martes' },
    { short: 'Mié', full: 'Miércoles' },
    { short: 'Jue', full: 'Jueves' },
    { short: 'Vie', full: 'Viernes' },
    { short: 'Sáb', full: 'Sábado' },
    { short: 'Dom', full: 'Domingo' },
];

/** Displays monthly summaries without requesting or enabling future dates. */
export function MonthlyTimeTrackingGrid({
    month,
    currentMonth,
    today,
    summaries,
    selectedDate,
    isPending,
    error,
    onMonthChange,
    onSelectDate,
    onRetry,
}: MonthlyTimeTrackingGridProps) {
    const [year, monthNumber] = month.split('-').map(Number);
    const firstOfMonth = new Date(Date.UTC(year, monthNumber - 1, 1));
    const monthStartWeekday = (firstOfMonth.getUTCDay() + 6) % 7;
    const daysInMonth = new Date(Date.UTC(year, monthNumber, 0)).getUTCDate();
    const calendarCells = Array.from({ length: 42 }, (_, index) => {
        const day = index - monthStartWeekday + 1;
        if (day < 1 || day > daysInMonth) return null;

        return {
            day,
            localDate: `${month}-${String(day).padStart(2, '0')}`,
        };
    });
    const weeks = Array.from({ length: 6 }, (_, index) => calendarCells.slice(index * 7, index * 7 + 7));
    const summariesByDate = new Map(summaries.map(summary => [summary.localDate, summary]));
    const monthLabel = new Intl.DateTimeFormat('es', {
        month: 'long',
        year: 'numeric',
        timeZone: 'UTC',
    }).format(firstOfMonth);

    return (
        <section className="monthly-tracking" aria-labelledby="monthly-tracking-title">
            <header className="monthly-tracking__header">
                <h2 id="monthly-tracking-title" aria-live="polite">{monthLabel}</h2>
                <nav className="monthly-tracking__navigation" aria-label="Navegación mensual">
                    <button
                        className="monthly-tracking__nav-button"
                        type="button"
                        aria-label="Mes anterior"
                        title="Mes anterior"
                        onClick={() => onMonthChange(shiftMonth(month, -1))}
                    >
                        <span aria-hidden="true">‹</span>
                    </button>
                    <button
                        className="monthly-tracking__nav-button"
                        type="button"
                        aria-label="Mes siguiente"
                        title="Mes siguiente"
                        disabled={month >= currentMonth}
                        onClick={() => onMonthChange(shiftMonth(month, 1))}
                    >
                        <span aria-hidden="true">›</span>
                    </button>
                </nav>
            </header>

            {isPending && <p className="time-tracking-message" role="status">Cargando resumen mensual…</p>}
            {error && (
                <p className="time-tracking-message time-tracking-message--error" role="alert">
                    {error.message}
                    <button type="button" onClick={onRetry}>Reintentar</button>
                </p>
            )}

            <div className="monthly-tracking__calendar" role="grid" aria-labelledby="monthly-tracking-title">
                <div className="monthly-tracking__week monthly-tracking__week--head" role="row">
                    {WEEKDAYS.map(weekday => (
                        <div key={weekday.full} className="monthly-tracking__weekday" role="columnheader">
                            <abbr title={weekday.full}>{weekday.short}</abbr>
                        </div>
                    ))}
                </div>
                <div className="monthly-tracking__weeks">
                    {weeks.map((week, weekIndex) => (
                        <div key={weekIndex} className="monthly-tracking__week" role="row">
                            {week.map((cell, dayIndex) => {
                                if (cell === null) {
                                    return <div key={`empty-${weekIndex}-${dayIndex}`} role="gridcell" aria-hidden="true" />;
                                }

                                const summary = summariesByDate.get(cell.localDate);
                                const isFuture = cell.localDate > today;
                                const isWithinThreshold = (summary?.totalMinutes ?? 0) <= 8 * 60;
                                const dayDescription = summary === undefined
                                    ? cell.localDate
                                    : `${cell.localDate}, ${formatMinutes(summary.totalMinutes)}${summary.isJustified ? ', justificado' : ''}`;

                                return (
                                    <div key={cell.localDate} className="monthly-tracking__cell" role="gridcell">
                                        <button
                                            className={`monthly-tracking__day${selectedDate === cell.localDate ? ' monthly-tracking__day--selected' : ''}${isFuture ? ' monthly-tracking__day--future' : ''}`}
                                            type="button"
                                            aria-label={isFuture ? `${cell.localDate}, fecha futura no disponible` : dayDescription}
                                            aria-pressed={selectedDate === cell.localDate}
                                            disabled={isFuture}
                                            onClick={() => onSelectDate(cell.localDate)}
                                        >
                                            <span className="monthly-tracking__day-number">{cell.day}</span>
                                            {!isFuture && summary && (
                                                <>
                                                    <span className="monthly-tracking__total">{formatMinutes(summary.totalMinutes)}</span>
                                                    <span className={`monthly-tracking__status ${isWithinThreshold ? 'monthly-tracking__status--green' : 'monthly-tracking__status--orange'}`}>
                                                        {isWithinThreshold ? '≤ 8 h' : '> 8 h'}
                                                    </span>
                                                    {summary.isJustified && (
                                                        <span className="monthly-tracking__justified" title="Día justificado">Justif.</span>
                                                    )}
                                                </>
                                            )}
                                        </button>
                                    </div>
                                );
                            })}
                        </div>
                    ))}
                </div>
            </div>
        </section>
    );
}

function shiftMonth(month: string, offset: number): string {
    const [year, monthNumber] = month.split('-').map(Number);
    const shiftedDate = new Date(Date.UTC(year, monthNumber - 1 + offset, 1));
    return `${shiftedDate.getUTCFullYear()}-${String(shiftedDate.getUTCMonth() + 1).padStart(2, '0')}`;
}

function formatMinutes(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;
    return `${hours} h ${String(remainingMinutes).padStart(2, '0')} min`;
}