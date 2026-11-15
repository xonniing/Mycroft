import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import type { TaskHistoryEvent } from '../types/taskHistory';
import { TaskHistoryPage } from './TaskHistoryPage';

const mocks = vi.hoisted(() => ({ useTaskHistory: vi.fn() }));

vi.mock('../hooks/useTaskHistory', () => ({ useTaskHistory: mocks.useTaskHistory }));

describe('TaskHistoryPage', () => {
    beforeEach(() => {
        const event: TaskHistoryEvent = {
            actorUserId: '11111111-1111-4111-8111-111111111111',
            actorName: 'Ada Lovelace',
            action: 'TaskStatusChanged',
            taskId: '22222222-2222-4222-8222-222222222222',
            taskTitle: 'Preparar informe',
            createdAt: '2026-11-14T12:00:00Z',
            previousStatus: 'ToDo',
            newStatus: 'InProgress',
            reason: null,
        };
        mocks.useTaskHistory.mockReturnValue({ data: [event], isPending: false, isError: false });
    });

    it('shows Pendiente for a ToDo status in task history', () => {
        render(
            <MemoryRouter initialEntries={['/tasks/22222222-2222-4222-8222-222222222222/history']}>
                <Routes>
                    <Route path="/tasks/:taskId/history" element={<TaskHistoryPage />} />
                </Routes>
            </MemoryRouter>,
        );

        expect(screen.getByRole('heading', { name: 'Estado cambiado: Pendiente → En curso' })).toBeInTheDocument();
    });
});