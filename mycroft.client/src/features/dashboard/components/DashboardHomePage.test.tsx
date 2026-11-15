import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import type { ActivityItemResponse } from '../types/dashboardDto';
import { DashboardHomePage } from './DashboardHomePage';

const mocks = vi.hoisted(() => ({ useDashboardSummary: vi.fn() }));

vi.mock('../hooks/useDashboardSummary', () => ({ useDashboardSummary: mocks.useDashboardSummary }));

describe('DashboardHomePage', () => {
    beforeEach(() => {
        const activity: ActivityItemResponse = {
            actorUserId: '11111111-1111-4111-8111-111111111111',
            actorName: 'Ada Lovelace',
            action: 'TaskStatusChanged',
            taskId: '22222222-2222-4222-8222-222222222222',
            taskTitle: 'Preparar informe',
            createdAt: '2026-11-14T12:00:00Z',
            previousStatus: 'ToDo',
            newStatus: 'InProgress',
        };
        mocks.useDashboardSummary.mockReturnValue({
            summary: {
                data: { pendingTasksCount: 1, blockedTasksCount: 0 },
                isLoading: false,
                error: null,
                retry: vi.fn(),
            },
            activity: { data: [activity], isLoading: false, error: null, retry: vi.fn() },
        });
    });

    it('shows Pendiente for ToDo in status activity', () => {
        render(<MemoryRouter><DashboardHomePage /></MemoryRouter>);

        const activityItem = screen.getByRole('listitem');
        expect(activityItem).toHaveTextContent('Pendiente');
        expect(activityItem).toHaveTextContent('En curso');
    });
});