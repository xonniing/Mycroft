import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { TasksApiError } from '../services/tasksApi';
import { TaskEditModal } from './TaskEditModal';

const mocks = vi.hoisted(() => ({
    useTaskForEdit: vi.fn(),
    useUpdateTask: vi.fn(),
    useProjects: vi.fn(),
}));

vi.mock('../hooks/useTaskForEdit', () => ({ useTaskForEdit: mocks.useTaskForEdit }));
vi.mock('../hooks/useUpdateTask', () => ({ useUpdateTask: mocks.useUpdateTask }));
vi.mock('../hooks/useProjects', () => ({ useProjects: mocks.useProjects }));

const taskId = '22222222-2222-4222-8222-222222222222';
const projectId = '11111111-1111-4111-8111-111111111111';
const archivedProjectMessage = 'Este proyecto está archivado y no admite modificaciones';

function renderModal(onClose = vi.fn()) {
    return render(<TaskEditModal taskId={taskId} onClose={onClose} />);
}

describe('TaskEditModal', () => {
    beforeEach(() => {
        mocks.useTaskForEdit.mockReturnValue({
            data: {
                title: 'Tarea original',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                updatedAt: null,
                dueDate: null,
                canEditDueDate: true,
            },
            isPending: false,
            isFetching: false,
            isError: false,
            refetch: vi.fn(),
        });
        mocks.useUpdateTask.mockReturnValue({ isPending: false, mutateAsync: vi.fn() });
        mocks.useProjects.mockReturnValue({
            data: [{ id: projectId, name: 'Proyecto Alfa' }],
            isPending: false,
            isError: false,
            refetch: vi.fn(),
        });
    });

    it('shows the archived project message and keeps the modal open after a rejected update', async () => {
        const user = userEvent.setup();
        const onClose = vi.fn();
        const mutateAsync = vi.fn().mockRejectedValue(new TasksApiError(409, archivedProjectMessage));
        mocks.useUpdateTask.mockReturnValue({ isPending: false, mutateAsync });
        renderModal(onClose);
        expect(screen.getByRole('option', { name: 'Pendiente' })).toHaveValue('ToDo');

        await user.clear(screen.getByLabelText('Título'));
        await user.type(screen.getByLabelText('Título'), 'Nuevo título');
        await user.click(screen.getByRole('button', { name: 'Guardar cambios' }));

        expect(await screen.findByRole('alert')).toHaveTextContent(archivedProjectMessage);
        expect(onClose).not.toHaveBeenCalled();
        expect(screen.getByRole('dialog')).toBeInTheDocument();
    });

    it('sends a null expected timestamp when editing a task without a status transition timestamp', async () => {
        const user = userEvent.setup();
        const onClose = vi.fn();
        const mutateAsync = vi.fn().mockResolvedValue(undefined);
        mocks.useUpdateTask.mockReturnValue({ isPending: false, mutateAsync });
        renderModal(onClose);

        await user.clear(screen.getByLabelText('Título'));
        await user.type(screen.getByLabelText('Título'), 'Título actualizado');
        await user.click(screen.getByRole('button', { name: 'Guardar cambios' }));

        await waitFor(() => expect(mutateAsync).toHaveBeenCalledWith({
            taskId,
            request: {
                title: 'Título actualizado',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                reason: null,
                dueDate: null,
                expectedUpdatedAt: null,
            },
        }));
        expect(onClose).toHaveBeenCalledOnce();
    });

    it('preloads and updates the due date at local midnight with the expected timestamp', async () => {
        const user = userEvent.setup();
        const updatedAt = '2026-11-14T12:00:00Z';
        const mutateAsync = vi.fn().mockResolvedValue(undefined);
        mocks.useTaskForEdit.mockReturnValue({
            data: {
                title: 'Tarea original',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                updatedAt,
                dueDate: '2026-11-15T00:00:00',
                canEditDueDate: true,
            },
            isPending: false,
            isFetching: false,
            isError: false,
            refetch: vi.fn(),
        });
        mocks.useUpdateTask.mockReturnValue({ isPending: false, mutateAsync });
        renderModal();

        const dueDateInput = screen.getByLabelText('Fecha de vencimiento');
        expect(dueDateInput).toHaveValue('2026-11-15');
        fireEvent.change(dueDateInput, { target: { value: '2026-11-18' } });
        await user.click(screen.getByRole('button', { name: 'Guardar cambios' }));

        await waitFor(() => expect(mutateAsync).toHaveBeenCalledWith({
            taskId,
            request: {
                title: 'Tarea original',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                reason: null,
                dueDate: '2026-11-18T00:00:00',
                expectedUpdatedAt: updatedAt,
            },
        }));
    });

    it('sends null when clearing an editable due date', async () => {
        const user = userEvent.setup();
        const updatedAt = '2026-11-14T12:00:00Z';
        const mutateAsync = vi.fn().mockResolvedValue(undefined);
        mocks.useTaskForEdit.mockReturnValue({
            data: {
                title: 'Tarea original',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                updatedAt,
                dueDate: '2026-11-15T00:00:00',
                canEditDueDate: true,
            },
            isPending: false,
            isFetching: false,
            isError: false,
            refetch: vi.fn(),
        });
        mocks.useUpdateTask.mockReturnValue({ isPending: false, mutateAsync });
        renderModal();

        fireEvent.change(screen.getByLabelText('Fecha de vencimiento'), { target: { value: '' } });
        await user.click(screen.getByRole('button', { name: 'Guardar cambios' }));

        await waitFor(() => expect(mutateAsync).toHaveBeenCalledWith({
            taskId,
            request: {
                title: 'Tarea original',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                reason: null,
                dueDate: null,
                expectedUpdatedAt: updatedAt,
            },
        }));
    });

    it('disables the due date field when the user lacks permission', () => {
        mocks.useTaskForEdit.mockReturnValue({
            data: {
                title: 'Tarea original',
                description: 'Descripción original',
                estimatedHours: 2,
                projectId,
                status: 'ToDo',
                updatedAt: null,
                dueDate: '2026-11-15T00:00:00',
                canEditDueDate: false,
            },
            isPending: false,
            isFetching: false,
            isError: false,
            refetch: vi.fn(),
        });

        renderModal();

        expect(screen.getByLabelText('Fecha de vencimiento')).toBeDisabled();
    });
});