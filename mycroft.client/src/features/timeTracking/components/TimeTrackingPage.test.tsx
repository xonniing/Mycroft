import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import type { useTimeTracking } from '../hooks/useTimeTracking';
import { TimeTrackingApiError } from '../services/timeTrackingApi';
import type { CreateTimeEntryRequest, CreateUserAbsenceRequest, DailyTimeSummary } from '../types/timeEntry';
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
        dailySummaryQuery: {
            data: overrides.summary ?? {
                localDate: '2026-11-23',
                totalMinutes: 0,
                isJustified: false,
                absence: null,
                entries: [],
            },
            isError: overrides.dailySummaryError !== undefined,
            error: overrides.dailySummaryError ?? null,
            isPending: overrides.dailySummaryPending ?? false,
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

    it('uses the server time zone and instant for date and datetime limits', () => {
        render(<TimeTrackingPage />);

        expect(screen.getByLabelText('Día del resumen')).toHaveValue('2026-11-23');
        expect(screen.getByLabelText('Día del resumen')).toHaveAttribute('max', '2026-11-23');
        expect(screen.getByLabelText('Inicio')).toHaveAttribute('max', '2026-11-23T00:30');
        expect(screen.getByText('Zona horaria: Pacific/Auckland')).toBeInTheDocument();
        expect(screen.getByText('No hay imputaciones para este día.')).toBeInTheDocument();
    });

    it('uses the green threshold through eight hours and orange above it', () => {
        const summary = {
            localDate: '2026-11-23',
            totalMinutes: 480,
            isJustified: false,
            absence: null,
            entries: [],
        } satisfies DailyTimeSummary;
        const { rerender } = render(<TimeTrackingPage />);
        configureTracking({ summary });
        rerender(<TimeTrackingPage />);

        expect(screen.getByText('Hasta 8 h')).toHaveClass('daily-summary__status--green');

        configureTracking({ summary: { ...summary, totalMinutes: 481 } });
        rerender(<TimeTrackingPage />);

        expect(screen.getByText('Más de 8 h')).toHaveClass('daily-summary__status--orange');
    });

    it('marks an absence as justification and disables time entry controls', () => {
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
        });

        render(<TimeTrackingPage />);

        expect(screen.getByText('Día justificado · Vacaciones')).toBeInTheDocument();
        expect(screen.getByText('Este día está cubierto por una ausencia y no admite imputaciones.')).toBeInTheDocument();
        expect(screen.getByLabelText('Tarea')).toBeDisabled();
        expect(screen.getByLabelText('Inicio')).toBeDisabled();
        expect(screen.getByLabelText('Fin')).toBeDisabled();
        expect(screen.getByRole('button', { name: 'Registrar imputación' })).toBeDisabled();
        expect(screen.queryByLabelText(/diagnóstico|detalle médico/i)).not.toBeInTheDocument();
    });

    it('shows loading and query error states accessibly', () => {
        configureTracking({ dailySummaryPending: true });
        const { rerender } = render(<TimeTrackingPage />);

        expect(screen.getByRole('status')).toHaveTextContent('Cargando resumen');

        configureTracking({ dailySummaryError: new Error('No se pudo cargar el resumen diario.') });
        rerender(<TimeTrackingPage />);

        expect(screen.getByRole('alert')).toHaveTextContent('No se pudo cargar el resumen diario.');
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

        await user.selectOptions(screen.getByLabelText('Tarea'), taskId);
        fireEvent.change(screen.getByLabelText('Inicio'), { target: { value: '2026-11-20T09:00' } });
        fireEvent.change(screen.getByLabelText('Fin'), { target: { value: '2026-11-20T10:00' } });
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

        await user.selectOptions(screen.getByLabelText('Tarea'), taskId);
        fireEvent.change(screen.getByLabelText('Inicio'), { target: { value: '2026-11-20T09:00' } });
        fireEvent.change(screen.getByLabelText('Fin'), { target: { value: '2026-11-20T10:00' } });
        await user.click(screen.getByRole('button', { name: 'Registrar imputación' }));

        expect(await screen.findByText('Imputación registrada.')).toBeInTheDocument();
        expect(createTimeEntry).toHaveBeenCalledTimes(1);
        expect(mocks.useTimeTracking).toHaveBeenLastCalledWith('2026-11-20');
    });

    it('submits inclusive absence dates without actor or medical fields', async () => {
        const user = userEvent.setup();
        const { createAbsence } = configureTracking();
        render(<TimeTrackingPage />);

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
});