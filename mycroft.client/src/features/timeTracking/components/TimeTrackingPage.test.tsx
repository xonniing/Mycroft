import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import type { useTimeTracking } from '../hooks/useTimeTracking';
import { TimeTrackingApiError } from '../services/timeTrackingApi';
import type {
    CreateTimeEntryRequest,
    CreateUserAbsenceRequest,
    DailyTimeSummary,
    MonthlyTimeSummary,
} from '../types/timeEntry';
import { TimeTrackingPage } from './TimeTrackingPage';

const mocks = vi.hoisted(() => ({ useTimeTracking: vi.fn() }));

vi.mock('../hooks/useTimeTracking', () => ({ useTimeTracking: mocks.useTimeTracking }));

const taskId = '11111111-1111-4111-8111-111111111111';
const task = { id: taskId, title: 'Preparar informe', status: 'InProgress' as const };
const serverContext = {
    timeZoneId: 'Pacific/Auckland',
    serverNowUtc: '2026-11-22T11:30:00Z',
};

interface TrackingOverrides {
    dailySummaryPending?: boolean;
    dailySummaryError?: Error | null;
    summary?: DailyTimeSummary;
    monthlySummaryPending?: boolean;
    monthlySummaryError?: Error | null;
    monthlySummaries?: MonthlyTimeSummary[];
    createTimeEntry?: (request: CreateTimeEntryRequest) => Promise<unknown>;
    createAbsence?: (request: CreateUserAbsenceRequest) => Promise<unknown>;
}

function configureTracking(overrides: TrackingOverrides = {}) {
    const createTimeEntry = vi.fn(overrides.createTimeEntry ?? (async () => ({})));
    const createAbsence = vi.fn(overrides.createAbsence ?? (async () => ({})));
    const state = {
        timeContextQuery: {
            data: serverContext,
            isError: false,
            error: null,
            refetch: vi.fn(),
        },
        eligibleTasksQuery: {
            data: [task],
            isError: false,
            isPending: false,
            refetch: vi.fn(),
        },
        monthlySummaryQuery: {
            data: overrides.monthlySummaries ?? [
                { localDate: '2026-11-20', totalMinutes: 120, isJustified: false },
                { localDate: '2026-11-23', totalMinutes: 0, isJustified: false },
            ],
            isError: overrides.monthlySummaryError !== undefined,
            error: overrides.monthlySummaryError ?? null,
            isPending: overrides.monthlySummaryPending ?? false,
            refetch: vi.fn(),
        },
        createTimeEntryMutation: { mutateAsync: createTimeEntry, isPending: false },
        createAbsenceMutation: { mutateAsync: createAbsence, isPending: false },
    };

    mocks.useTimeTracking.mockReturnValue(state as unknown as ReturnType<typeof useTimeTracking>);
    return { createTimeEntry, createAbsence };
}

describe('TimeTrackingPage', () => {
    beforeEach(() => {
        configureTracking();
    });

    it('uses the server local month and time context for date and time limits', async () => {
        const user = userEvent.setup();
        render(<TimeTrackingPage />);

        expect(screen.getByRole('heading', { name: /noviembre de 2026/i })).toBeInTheDocument();
        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));

        expect(screen.getByLabelText('Fecha de inicio')).toHaveAttribute('max', '2026-11-23');
        expect(screen.getByLabelText('Fecha de fin')).toHaveAttribute('max', '2026-11-23');
        expect(screen.getByLabelText('Hora de inicio')).not.toHaveAttribute('max');
        expect(screen.getByLabelText('Hora de fin')).not.toHaveAttribute('max');
        fireEvent.change(screen.getByLabelText('Fecha de inicio'), { target: { value: '2026-11-23' } });
        fireEvent.change(screen.getByLabelText('Fecha de fin'), { target: { value: '2026-11-23' } });
        expect(screen.getByLabelText('Hora de inicio')).toHaveAttribute('max', '00:30');
        expect(screen.getByLabelText('Hora de fin')).toHaveAttribute('max', '00:30');
        fireEvent.change(screen.getByLabelText('Fecha de inicio'), { target: { value: '2026-11-20' } });
        expect(screen.getByLabelText('Hora de inicio')).not.toHaveAttribute('max');
        expect(screen.getByText('Zona horaria: Pacific/Auckland')).toBeInTheDocument();
    });

    it('uses the green threshold through eight hours and orange above it', () => {
        const summaries: MonthlyTimeSummary[] = [
            { localDate: '2026-11-23', totalMinutes: 480, isJustified: false },
        ];
        const { rerender } = render(<TimeTrackingPage />);
        configureTracking({ monthlySummaries: summaries });
        rerender(<TimeTrackingPage />);

        expect(screen.getByText('≤ 8 h')).toHaveClass('monthly-tracking__status--green');

        configureTracking({ monthlySummaries: [{ ...summaries[0], totalMinutes: 481 }] });
        rerender(<TimeTrackingPage />);

        expect(screen.getByText('> 8 h')).toHaveClass('monthly-tracking__status--orange');
    });

    it('marks an absence as justification and disables the time entry action', () => {
        configureTracking({
            summary: {
                localDate: '2026-11-23',
                totalMinutes: 30,
                isJustified: true,
                absence: {
                    id: '22222222-2222-4222-8222-222222222222',
                    startDate: '2026-11-23',
                    endDate: '2026-11-24',
                    absenceType: 'Vacation',
                    createdAt: '2026-11-20T12:00:00Z',
                },
                entries: [],
            },
            monthlySummaries: [{ localDate: '2026-11-23', totalMinutes: 30, isJustified: true }],
        });

        render(<TimeTrackingPage />);

        expect(screen.getByText('Justif.')).toHaveAttribute('title', 'Día justificado');
        expect(screen.getByText('Este día está cubierto por una ausencia y no admite imputaciones.')).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Nueva imputación' })).toBeDisabled();
        expect(screen.queryByLabelText(/diagnóstico|detalle médico/i)).not.toBeInTheDocument();
    });

    it('shows monthly loading and query error states accessibly', () => {
        configureTracking({ monthlySummaryPending: true });
        const { rerender } = render(<TimeTrackingPage />);

        expect(screen.getByRole('status')).toHaveTextContent('Cargando resumen mensual');

        configureTracking({ monthlySummaryError: new Error('No se pudo cargar el resumen mensual.') });
        rerender(<TimeTrackingPage />);

        expect(screen.getByRole('alert')).toHaveTextContent('No se pudo cargar el resumen mensual.');
    });

    it.each([
        [409, 'Conflicto de horario: Ya tienes una tarea en este rango'],
        [400, 'StartTime is ambiguous or invalid in the configured time zone.'],
    ])('shows server validation error %i for a rejected time entry', async (_status, message) => {
        const user = userEvent.setup();
        const { createTimeEntry } = configureTracking({
            createTimeEntry: async () => {
                throw new TimeTrackingApiError(Number(_status), message);
            },
        });
        render(<TimeTrackingPage />);

        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));
        await user.selectOptions(screen.getByLabelText('Tarea'), taskId);
        fireEvent.change(screen.getByLabelText('Fecha de inicio'), { target: { value: '2026-11-20' } });
        fireEvent.change(screen.getByLabelText('Hora de inicio'), { target: { value: '09:00' } });
        fireEvent.change(screen.getByLabelText('Fecha de fin'), { target: { value: '2026-11-20' } });
        fireEvent.change(screen.getByLabelText('Hora de fin'), { target: { value: '10:00' } });
        await user.click(screen.getByRole('button', { name: 'Registrar imputación' }));

        expect(await screen.findByRole('alert')).toHaveTextContent(message);
        expect(createTimeEntry).toHaveBeenCalledWith({
            taskId,
            startTime: '2026-11-20T09:00',
            endTime: '2026-11-20T10:00',
        });
    });

    it('confirms a successful time entry and selects its local date', async () => {
        const user = userEvent.setup();
        const { createTimeEntry } = configureTracking();
        render(<TimeTrackingPage />);

        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));
        await user.selectOptions(screen.getByLabelText('Tarea'), taskId);
        fireEvent.change(screen.getByLabelText('Fecha de inicio'), { target: { value: '2026-11-20' } });
        fireEvent.change(screen.getByLabelText('Hora de inicio'), { target: { value: '09:00' } });
        fireEvent.change(screen.getByLabelText('Fecha de fin'), { target: { value: '2026-11-20' } });
        fireEvent.change(screen.getByLabelText('Hora de fin'), { target: { value: '10:00' } });
        await user.click(screen.getByRole('button', { name: 'Registrar imputación' }));

        expect(await screen.findByText('Imputación registrada.')).toBeInTheDocument();
        expect(createTimeEntry).toHaveBeenCalledTimes(1);
        expect(mocks.useTimeTracking).toHaveBeenLastCalledWith('2026-11-20', undefined);
    });

    it('opens the absence modal and submits inclusive dates without actor or medical fields', async () => {
        const user = userEvent.setup();
        const { createAbsence } = configureTracking();
        render(<TimeTrackingPage />);

        await user.click(screen.getByRole('button', { name: 'Nueva ausencia' }));
        expect(screen.getByRole('dialog', { name: 'Nueva ausencia' })).toBeInTheDocument();
        await user.selectOptions(screen.getByLabelText('Tipo'), 'SickLeave');
        fireEvent.change(screen.getByLabelText('Desde'), { target: { value: '2026-11-24' } });
        fireEvent.change(screen.getByLabelText('Hasta'), { target: { value: '2026-11-26' } });
        await user.click(screen.getByRole('button', { name: 'Guardar ausencia' }));

        await waitFor(() => expect(createAbsence).toHaveBeenCalledWith({
            startDate: '2026-11-24',
            endDate: '2026-11-26',
            absenceType: 'SickLeave',
        }));
        expect(await screen.findByText('Ausencia registrada.')).toBeInTheDocument();
    });

    it('combines separate date and time values as wall-times across midnight', async () => {
        const user = userEvent.setup();
        const { createTimeEntry } = configureTracking();
        render(<TimeTrackingPage />);

        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));
        await user.selectOptions(screen.getByLabelText('Tarea'), taskId);
        fireEvent.change(screen.getByLabelText('Fecha de inicio'), { target: { value: '2026-11-20' } });
        fireEvent.change(screen.getByLabelText('Hora de inicio'), { target: { value: '23:30' } });
        fireEvent.change(screen.getByLabelText('Fecha de fin'), { target: { value: '2026-11-21' } });
        fireEvent.change(screen.getByLabelText('Hora de fin'), { target: { value: '01:15' } });
        await user.click(screen.getByRole('button', { name: 'Registrar imputación' }));

        await waitFor(() => expect(createTimeEntry).toHaveBeenCalledWith({
            taskId,
            startTime: '2026-11-20T23:30',
            endTime: '2026-11-21T01:15',
        }));
    });

    it('selects a date before opening the entry modal and disables future days', async () => {
        const user = userEvent.setup();
        render(<TimeTrackingPage />);

        const selectedDay = screen.getByRole('button', { name: /2026-11-20/ });
        await user.click(selectedDay);

        expect(selectedDay).toHaveAttribute('aria-pressed', 'true');
        expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
        expect(screen.getByRole('button', { name: '2026-11-24, fecha futura no disponible' })).toBeDisabled();

        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));

        expect(screen.getByRole('dialog', { name: 'Nueva imputación' })).toBeInTheDocument();
        expect(screen.getByLabelText('Fecha de inicio')).toHaveValue('2026-11-20');
        expect(screen.getByLabelText('Hora de inicio')).toHaveValue('');
        expect(screen.getByLabelText('Fecha de fin')).toHaveValue('');
    });

    it('navigates to previous months and never advances beyond the current month', async () => {
        const user = userEvent.setup();
        render(<TimeTrackingPage />);

        await user.click(screen.getByRole('button', { name: 'Mes anterior' }));
        expect(screen.getByRole('heading', { name: /octubre de 2026/i })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Mes siguiente' })).toBeEnabled();

        await user.click(screen.getByRole('button', { name: 'Mes siguiente' }));
        expect(screen.getByRole('heading', { name: /noviembre de 2026/i })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Mes siguiente' })).toBeDisabled();
        expect(mocks.useTimeTracking).toHaveBeenLastCalledWith('', undefined);
    });

    it('closes the active dialog with Escape without opening the other workflow', async () => {
        const user = userEvent.setup();
        render(<TimeTrackingPage />);

        await user.click(screen.getByRole('button', { name: 'Nueva imputación' }));
        expect(screen.getByRole('dialog', { name: 'Nueva imputación' })).toBeInTheDocument();
        await user.keyboard('{Escape}');

        expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
        expect(screen.queryByLabelText('Tipo')).not.toBeInTheDocument();
    });
});