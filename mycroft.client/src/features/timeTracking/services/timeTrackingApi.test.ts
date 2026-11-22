import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { TimeTrackingApiError, timeTrackingApi } from './timeTrackingApi';

const fetchMock = vi.fn<typeof fetch>();

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

describe('timeTrackingApi', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('sends the session token when reading server context, eligible tasks, and a local date summary', async () => {
        fetchMock.mockResolvedValue(createResponse(200, {}));

        await timeTrackingApi.getTimeContext('session-token');
        await timeTrackingApi.getEligibleTasks('session-token');
        await timeTrackingApi.getDailySummary('session-token', '2026-11-23');
        await timeTrackingApi.getMonthlySummary('session-token', 2026, 11);

        expect(fetchMock.mock.calls.map(([url]) => url)).toEqual([
            '/api/v1/time-entries/context',
            '/api/v1/time-entries/eligible-tasks',
            '/api/v1/time-entries/daily?date=2026-11-23',
            '/api/v1/time-entries/monthly?year=2026&month=11',
        ]);
        for (const [, init] of fetchMock.mock.calls) {
            expect(new Headers(init?.headers).get('Authorization')).toBe('Bearer session-token');
        }
    });

    it('sends the session token and abort signal for monthly summaries without actor or tenant IDs', async () => {
        fetchMock.mockResolvedValue(createResponse(200, []));
        const signal = new AbortController().signal;

        await timeTrackingApi.getMonthlySummary('session-token', 2026, 11, signal);

        expect(fetchMock).toHaveBeenCalledWith(
            '/api/v1/time-entries/monthly?year=2026&month=11',
            expect.objectContaining({ signal }),
        );
        const [, init] = fetchMock.mock.calls[0];
        expect(new Headers(init?.headers).get('Authorization')).toBe('Bearer session-token');
        expect(String(init?.body ?? '')).not.toMatch(/UserId|OrganizationId/i);
    });

    it('preserves the monthly endpoint HTTP status and problem detail', async () => {
        fetchMock.mockResolvedValue(createResponse(400, { detail: 'Future months cannot be queried.' }));

        await expect(timeTrackingApi.getMonthlySummary('session-token', 2026, 12)).rejects.toEqual(
            expect.objectContaining<Partial<TimeTrackingApiError>>({
                name: 'TimeTrackingApiError',
                statusCode: 400,
                message: 'Future months cannot be queried.',
            }),
        );
    });

    it('sends wall-clock values unchanged and excludes actor and tenant from a time entry request', async () => {
        fetchMock.mockResolvedValue(createResponse(201, { id: 'entry-id' }));
        const request = {
            taskId: '11111111-1111-4111-8111-111111111111',
            startTime: '2026-11-20T09:00',
            endTime: '2026-11-20T10:00',
        };

        await timeTrackingApi.createTimeEntry('session-token', request);

        const [, init] = fetchMock.mock.calls[0];
        expect(init?.method).toBe('POST');
        expect(JSON.parse(String(init?.body))).toEqual(request);
        expect(String(init?.body)).not.toContain('UserId');
        expect(String(init?.body)).not.toContain('OrganizationId');
        expect(new Headers(init?.headers).get('Authorization')).toBe('Bearer session-token');
    });

    it('sends only inclusive dates and absence type when creating an absence', async () => {
        fetchMock.mockResolvedValue(createResponse(201, { id: 'absence-id' }));
        const request = {
            startDate: '2026-11-24',
            endDate: '2026-11-26',
            absenceType: 'SickLeave' as const,
        };

        await timeTrackingApi.createAbsence('session-token', request);

        const [url, init] = fetchMock.mock.calls[0];
        expect(url).toBe('/api/v1/user-absences');
        expect(JSON.parse(String(init?.body))).toEqual(request);
        expect(String(init?.body)).not.toMatch(/UserId|OrganizationId|diagnosis|medical/i);
    });

    it.each([
        { status: 400, payload: { errors: { StartTime: ['StartTime is invalid.'] }, message: 'fallback' }, message: 'StartTime is invalid.' },
        { status: 409, payload: { detail: 'Conflicto de horario: Ya tienes una tarea en este rango' }, message: 'Conflicto de horario: Ya tienes una tarea en este rango' },
    ])('preserves HTTP $status and the server message', async ({ status, payload, message }) => {
        fetchMock.mockResolvedValue(createResponse(status, payload));

        await expect(timeTrackingApi.createTimeEntry('session-token', {
            taskId: '11111111-1111-4111-8111-111111111111',
            startTime: '2026-11-20T09:00',
            endTime: '2026-11-20T10:00',
        })).rejects.toEqual(expect.objectContaining<Partial<TimeTrackingApiError>>({
            name: 'TimeTrackingApiError',
            statusCode: status,
            message,
        }));
    });
});