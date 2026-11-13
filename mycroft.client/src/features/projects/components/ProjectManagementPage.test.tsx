import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ProjectManagementPage } from './ProjectManagementPage';

const mocks = vi.hoisted(() => ({
    useProjectManagement: vi.fn(),
    createProject: vi.fn(),
    updateProject: vi.fn(),
    deleteProject: vi.fn(),
    refetch: vi.fn(),
}));

vi.mock('../hooks/useProjectManagement', () => ({
    useProjectManagement: mocks.useProjectManagement,
}));

const projectId = '11111111-1111-4111-8111-111111111111';
const project = { id: projectId, name: 'Proyecto Alfa' };

describe('ProjectManagementPage', () => {
    beforeEach(() => {
        vi.clearAllMocks();
        mocks.createProject.mockResolvedValue({ id: projectId });
        mocks.updateProject.mockResolvedValue(undefined);
        mocks.deleteProject.mockResolvedValue(undefined);
        mocks.useProjectManagement.mockReturnValue({
            projectsQuery: {
                data: [project],
                isPending: false,
                isError: false,
                refetch: mocks.refetch,
            },
            createProject: { mutateAsync: mocks.createProject, isPending: false },
            updateProject: { mutateAsync: mocks.updateProject, isPending: false },
            deleteProject: { mutateAsync: mocks.deleteProject, isPending: false },
        });
    });

    it('creates a project with only the trimmed name', async () => {
        const user = userEvent.setup();
        render(<ProjectManagementPage />);

        await user.type(screen.getByLabelText('Nombre del proyecto'), '  Nuevo proyecto  ');
        await user.click(screen.getByRole('button', { name: 'Crear proyecto' }));

        expect(mocks.createProject).toHaveBeenCalledWith({ name: 'Nuevo proyecto' });
    });

    it('renames a project using its GUID only internally', async () => {
        const user = userEvent.setup();
        render(<ProjectManagementPage />);

        await user.click(screen.getByRole('button', { name: 'Renombrar Proyecto Alfa' }));
        const nameInput = screen.getByLabelText('Nuevo nombre de Proyecto Alfa');
        await user.clear(nameInput);
        await user.type(nameInput, 'Proyecto Beta');
        await user.click(screen.getByRole('button', { name: 'Guardar nombre' }));

        expect(mocks.updateProject).toHaveBeenCalledWith({
            projectId,
            project: { name: 'Proyecto Beta' },
        });
    });

    it('requires a separate confirmation before logical deletion', async () => {
        const user = userEvent.setup();
        render(<ProjectManagementPage />);

        await user.click(screen.getByRole('button', { name: 'Eliminar Proyecto Alfa' }));
        expect(screen.getByText('¿Eliminar «Proyecto Alfa»? Las tareas asociadas se conservarán.'))
            .toBeInTheDocument();
        await user.click(screen.getByRole('button', { name: 'Cancelar eliminación' }));
        expect(mocks.deleteProject).not.toHaveBeenCalled();

        await user.click(screen.getByRole('button', { name: 'Eliminar Proyecto Alfa' }));
        await user.click(screen.getByRole('button', { name: 'Confirmar eliminación' }));

        expect(mocks.deleteProject).toHaveBeenCalledWith(projectId);
    });

    it('keeps the entered name and reports a recoverable create error', async () => {
        mocks.createProject.mockRejectedValue(new Error('Network unavailable'));
        const user = userEvent.setup();
        render(<ProjectManagementPage />);
        const nameInput = screen.getByLabelText('Nombre del proyecto');

        await user.type(nameInput, 'Proyecto pendiente');
        await user.click(screen.getByRole('button', { name: 'Crear proyecto' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('No se pudo crear el proyecto.');
        expect(nameInput).toHaveValue('Proyecto pendiente');
    });

    it('shows loading, empty and query error states', () => {
        mocks.useProjectManagement.mockReturnValueOnce({
            projectsQuery: { data: undefined, isPending: true, isError: false, refetch: mocks.refetch },
            createProject: { mutateAsync: mocks.createProject, isPending: false },
            updateProject: { mutateAsync: mocks.updateProject, isPending: false },
            deleteProject: { mutateAsync: mocks.deleteProject, isPending: false },
        });
        const { rerender } = render(<ProjectManagementPage />);
        expect(screen.getByRole('status')).toHaveTextContent('Cargando proyectos');

        mocks.useProjectManagement.mockReturnValueOnce({
            projectsQuery: { data: [], isPending: false, isError: false, refetch: mocks.refetch },
            createProject: { mutateAsync: mocks.createProject, isPending: false },
            updateProject: { mutateAsync: mocks.updateProject, isPending: false },
            deleteProject: { mutateAsync: mocks.deleteProject, isPending: false },
        });
        rerender(<ProjectManagementPage />);
        expect(screen.getByRole('status')).toHaveTextContent('Aún no hay proyectos.');

        mocks.useProjectManagement.mockReturnValueOnce({
            projectsQuery: { data: undefined, isPending: false, isError: true, refetch: mocks.refetch },
            createProject: { mutateAsync: mocks.createProject, isPending: false },
            updateProject: { mutateAsync: mocks.updateProject, isPending: false },
            deleteProject: { mutateAsync: mocks.deleteProject, isPending: false },
        });
        rerender(<ProjectManagementPage />);
        fireEvent.click(screen.getByRole('button', { name: 'Reintentar' }));
        expect(mocks.refetch).toHaveBeenCalledOnce();
        expect(screen.getByRole('alert')).toHaveTextContent('No se pudieron cargar los proyectos.');
    });
});