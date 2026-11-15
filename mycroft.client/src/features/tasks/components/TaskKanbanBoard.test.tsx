import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import type { PropsWithChildren } from 'react';
import { MemoryRouter } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { DragEndEvent } from '@dnd-kit/core';
import { AuthSessionContext } from '../../../shared/auth/AuthSessionContext';
import { TasksApiError, tasksApi } from '../services/tasksApi';
import type { TaskListItem } from '../types/taskDto';
import { TaskKanbanBoard } from './TaskKanbanBoard';

const task: TaskListItem = {
    id: '22222222-2222-4222-8222-222222222222',
    title: 'Preparar informe',
    status: 'ToDo',
    estimatedHours: 2,
    dueDate: null,
    createdAt: '2026-11-14T12:00:00Z',
};
const archivedProjectMessage = 'Este proyecto está archivado y no admite modificaciones';

vi.mock('@dnd-kit/core', async importOriginal => {
    const actual = await importOriginal<typeof import('@dnd-kit/core')>();
    return {
        ...actual,
        DndContext: ({ children, onDragEnd }: PropsWithChildren<{
            onDragEnd?: (event: DragEndEvent) => void;
        }>) => (
            <div>
                {children}
                <button
                    type="button"
                    onClick={() => onDragEnd?.({
                        active: { id: task.id },
                        over: { id: 'InProgress' },
                    } as DragEndEvent)}
                >
                    Simular movimiento a En curso
                </button>
            </div>
        ),
        useDraggable: () => ({
            attributes: {},
            isDragging: false,
            listeners: {},
            setActivatorNodeRef: () => undefined,
            setNodeRef: () => undefined,
            transform: null,
        }),
        useDroppable: () => ({
            isOver: false,
            setNodeRef: () => undefined,
        }),
    };
});

function renderBoard() {
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });
    return render(
        <QueryClientProvider client={queryClient}>
            <AuthSessionContext.Provider value={{
                accessToken: 'session-token',
                isAuthenticated: true,
                role: null,
                setAccessToken: vi.fn(),
                logout: vi.fn(),
            }}>
                <MemoryRouter>
                    <TaskKanbanBoard />
                </MemoryRouter>
            </AuthSessionContext.Provider>
        </QueryClientProvider>,
    );
}

describe('TaskKanbanBoard archived project handling', () => {
    beforeEach(() => {
        vi.spyOn(tasksApi, 'getTasks').mockImplementation(async (_token, filters) => {
            const items = filters.status === 'ToDo' ? [task] : [];
            return { items, page: 1, pageSize: 50, totalCount: items.length };
        });
        vi.spyOn(tasksApi, 'changeTaskStatus').mockRejectedValue(
            new TasksApiError(409, archivedProjectMessage),
        );
    });

    afterEach(() => {
        vi.restoreAllMocks();
    });

    it('shows an accessible archived-project alert and rolls the task back to its original column', async () => {
        renderBoard();

        await screen.findByRole('button', {
            name: 'Mover tarea Preparar informe. Estado actual: Pendiente.',
        });
        await screen.findByRole('button', { name: 'Simular movimiento a En curso' });
        await screen.getByRole('button', { name: 'Simular movimiento a En curso' }).click();

        expect(await screen.findByRole('alert')).toHaveTextContent(archivedProjectMessage);
        await waitFor(() => {
            const todoColumn = screen.getByRole('region', { name: 'Pendiente' });
            const inProgressColumn = screen.getByRole('region', { name: 'En curso' });
            expect(todoColumn).toHaveTextContent('Preparar informe');
            expect(inProgressColumn).not.toHaveTextContent('Preparar informe');
        });
        expect(tasksApi.changeTaskStatus).toHaveBeenCalledWith(
            'session-token',
            task.id,
            { newStatus: 'InProgress', comment: null },
        );
        expect(screen.getByRole('status')).not.toHaveTextContent('ahora está en');
    });
});