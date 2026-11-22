import { useEffect, useId, useRef, useState, type KeyboardEvent } from 'react';
import { TimeEntryForm } from './TimeEntryForm';
import { UserAbsenceForm } from './UserAbsenceForm';
import { MonthlyTimeTrackingGrid } from './MonthlyTimeTrackingGrid';
import { useTimeTracking } from '../hooks/useTimeTracking';
import './TimeTrackingPage.css';

/** Provides authenticated monthly time tracking and absence workflows. */
export function TimeTrackingPage() {
    const [selectedDate, setSelectedDate] = useState('');
    const [selectedMonth, setSelectedMonth] = useState('');
    const [openDialog, setOpenDialog] = useState<'entry' | 'absence' | null>(null);
    const tracking = useTimeTracking(selectedDate, selectedMonth || undefined);
    const timeContext = tracking.timeContextQuery.data;
    const serverToday = timeContext === undefined
        ? ''
        : formatDateInTimeZone(timeContext.serverNowUtc, timeContext.timeZoneId);
    const serverLocalNow = timeContext === undefined
        ? ''
        : formatDateTimeInTimeZone(timeContext.serverNowUtc, timeContext.timeZoneId);
    const currentMonth = serverToday.slice(0, 7);
    const displayedMonth = selectedMonth || currentMonth;
    const monthlySummaries = tracking.monthlySummaryQuery.data ?? [];
    const summaryDate = selectedDate || serverToday;
    const isSummaryPending = summaryDate.slice(0, 7) === displayedMonth
        && tracking.monthlySummaryQuery.isPending;
    const isAbsent = monthlySummaries.some(summary =>
        summary.localDate === summaryDate && summary.isJustified);
    const isEntryDisabled = timeContext === undefined
        || tracking.eligibleTasksQuery.isPending
        || tracking.eligibleTasksQuery.data?.length === 0
        || isAbsent
        || isSummaryPending;

    function selectMonth(month: string): void {
        setSelectedMonth(month === currentMonth ? '' : month);
        setSelectedDate('');
        setOpenDialog(null);
    }

    function selectDate(localDate: string): void {
        setSelectedDate(localDate);
    }

    function keepMonthForDate(localDate: string): void {
        const month = localDate.slice(0, 7);
        setSelectedMonth(month === currentMonth ? '' : month);
    }

    return (
        <section className="time-tracking-page" aria-labelledby="time-tracking-title">
            <header className="time-tracking-page__header">
                <div>
                    <p className="time-tracking-eyebrow">TIEMPO Y AUSENCIAS</p>
                    <h1 id="time-tracking-title">Control horario</h1>
                    <p className="time-tracking-page__lead">Imputaciones inmutables y resumen por mes local.</p>
                </div>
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
            <div className="time-tracking-actions" aria-label="Acciones de control horario">
                <button
                    className="time-tracking-button"
                    type="button"
                    disabled={isEntryDisabled}
                    onClick={() => setOpenDialog('entry')}
                >
                    Nueva imputación
                </button>
                <button
                    className="time-tracking-button time-tracking-button--secondary"
                    type="button"
                    disabled={timeContext === undefined || tracking.createAbsenceMutation.isPending}
                    onClick={() => setOpenDialog('absence')}
                >
                    Nueva ausencia
                </button>
            </div>

            {isAbsent && (
                <p className="time-tracking-message time-tracking-message--warning" role="status">
                    Este día está cubierto por una ausencia y no admite imputaciones.
                </p>
            )}

            {displayedMonth !== '' && timeContext && (
                <MonthlyTimeTrackingGrid
                    month={displayedMonth}
                    currentMonth={currentMonth}
                    today={serverToday}
                    summaries={monthlySummaries}
                    selectedDate={selectedDate}
                    isPending={tracking.monthlySummaryQuery.isPending}
                    error={tracking.monthlySummaryQuery.error}
                    onMonthChange={selectMonth}
                    onSelectDate={selectDate}
                    onRetry={() => void tracking.monthlySummaryQuery.refetch()}
                />
            )}

            {openDialog === 'entry' && (
                <TimeTrackingModal title="Nueva imputación" onClose={() => setOpenDialog(null)}>
                    <TimeEntryForm
                        tasks={tracking.eligibleTasksQuery.data ?? []}
                        timeZoneId={timeContext?.timeZoneId ?? '...'}
                        maxLocalDateTime={serverLocalNow}
                        initialStartDate={selectedDate || undefined}
                        disabled={isEntryDisabled || tracking.createTimeEntryMutation.isPending}
                        onSubmit={async request => {
                            await tracking.createTimeEntryMutation.mutateAsync(request);
                            const localDate = request.startTime.slice(0, 10);
                            setSelectedDate(localDate);
                            keepMonthForDate(localDate);
                        }}
                    />
                </TimeTrackingModal>
            )}

            {openDialog === 'absence' && (
                <TimeTrackingModal title="Nueva ausencia" onClose={() => setOpenDialog(null)}>
                    <UserAbsenceForm
                        disabled={tracking.createAbsenceMutation.isPending || timeContext === undefined}
                        onSubmit={async request => {
                            await tracking.createAbsenceMutation.mutateAsync(request);
                            setSelectedDate(request.startDate);
                            keepMonthForDate(request.startDate);
                        }}
                    />
                </TimeTrackingModal>
            )}
        </section>
    );
}

interface TimeTrackingModalProps {
    title: string;
    onClose: () => void;
    children: React.ReactNode;
}

function TimeTrackingModal({ title, onClose, children }: TimeTrackingModalProps) {
    const dialogRef = useRef<HTMLElement>(null);
    const titleId = useId();

    useEffect(() => {
        dialogRef.current?.focus();
    }, []);

    function handleDialogKeyDown(event: KeyboardEvent<HTMLElement>): void {
        if (event.key === 'Escape') {
            event.preventDefault();
            onClose();
            return;
        }

        if (event.key !== 'Tab') return;
        const focusableElements = dialogRef.current?.querySelectorAll<HTMLElement>(
            'button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled])',
        );
        if (focusableElements === undefined || focusableElements.length === 0) return;

        const firstElement = focusableElements[0];
        const lastElement = focusableElements[focusableElements.length - 1];
        if (event.shiftKey && document.activeElement === firstElement) {
            event.preventDefault();
            lastElement.focus();
        } else if (!event.shiftKey && document.activeElement === lastElement) {
            event.preventDefault();
            firstElement.focus();
        }
    }

    return (
        <div className="monthly-tracking-modal-overlay">
            <section
                ref={dialogRef}
                className="monthly-tracking-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby={titleId}
                tabIndex={-1}
                onKeyDown={handleDialogKeyDown}
            >
                <header className="monthly-tracking-modal__header">
                    <h2 id={titleId}>{title}</h2>
                    <button
                        className="monthly-tracking-modal__close"
                        type="button"
                        aria-label={`Cerrar ${title.toLowerCase()}`}
                        onClick={onClose}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </header>
                {children}
            </section>
        </div>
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