import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { CreateTaskModal } from './CreateTaskModal';

const mocks = vi.hoisted(() => ({
    useCreateTask: vi.fn(),
    useProjects: vi.fn(),
}));

vi.mock('../hooks/useCreateTask', () => ({ useCreateTask: mocks.useCreateTask }));
vi.mock('../hooks/useProjects', () => ({ useProjects: mocks.useProjects }));

const projectId = '11111111-1111-4111-8111-111111111111';

function renderModal(onCancel = vi.fn(), onCreated = vi.fn()) {
    return render(<CreateTaskModal onCancel={onCancel} onCreated={onCreated} />);
}

describe('CreateTaskModal', () => {
    beforeEach(() => {
        mocks.useProjects.mockReturnValue({
            data: [{ id: projectId, name: 'Proyecto Alfa' }],
            isPending: false,
            isError: false,
            refetch: vi.fn(),
        });
        mocks.useCreateTask.mockReturnValue({ isPending: false, mutateAsync: vi.fn() });
    });

    it('requires a project and enables creation only when all required fields are valid', async () => {
        const user = userEvent.setup();
        renderModal();

        const createButton = screen.getByRole('button', { name: 'Crear tarea' });
        const projectSelect = screen.getByLabelText('Proyecto');
        expect(createButton).toBeDisabled();
        expect(projectSelect).toHaveAttribute('aria-required', 'true');

        await user.type(screen.getByLabelText('Título'), 'Preparar informe');
        await user.type(screen.getByLabelText('Descripción'), 'Resumen del proyecto');
        await user.type(screen.getByLabelText('Horas estimadas'), '3');
        await user.selectOptions(projectSelect, projectId);

        expect(createButton).toBeEnabled();
    });

    it('keeps creation disabled for invalid estimated hours', async () => {
        const user = userEvent.setup();
        renderModal();

        await user.type(screen.getByLabelText('Título'), 'Preparar informe');
        await user.type(screen.getByLabelText('Descripción'), 'Resumen del proyecto');
        await user.type(screen.getByLabelText('Horas estimadas'), '1.5');
        await user.selectOptions(screen.getByLabelText('Proyecto'), projectId);

        expect(screen.getByRole('button', { name: 'Crear tarea' })).toBeDisabled();
    });

    it('cancels without creating a task', () => {
        const onCancel = vi.fn();
        const onCreated = vi.fn();
        renderModal(onCancel, onCreated);

        fireEvent.click(screen.getByRole('button', { name: 'Cancelar' }));

        expect(onCancel).toHaveBeenCalledOnce();
        expect(onCreated).not.toHaveBeenCalled();
        expect(mocks.useCreateTask.mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
    });
});