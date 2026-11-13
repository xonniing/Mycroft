import { useState, type FormEvent } from 'react';
import { useProjectManagement } from '../hooks/useProjectManagement';
import './ProjectManagementPage.css';

/** Displays and manages the authenticated organization's projects. */
export function ProjectManagementPage() {
    const { projectsQuery, createProject, updateProject, deleteProject } = useProjectManagement();
    const [newProjectName, setNewProjectName] = useState('');
    const [editingProjectId, setEditingProjectId] = useState<string | null>(null);
    const [editedProjectName, setEditedProjectName] = useState('');
    const [confirmingDeleteProjectId, setConfirmingDeleteProjectId] = useState<string | null>(null);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const projects = projectsQuery.data ?? [];

    async function handleCreateProject(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setErrorMessage(null);

        try {
            await createProject.mutateAsync({ name: newProjectName.trim() });
            setNewProjectName('');
        } catch {
            setErrorMessage('No se pudo crear el proyecto. Revisa la conexión e inténtalo de nuevo.');
        }
    }

    function beginEdit(projectId: string, projectName: string) {
        setEditingProjectId(projectId);
        setEditedProjectName(projectName);
        setConfirmingDeleteProjectId(null);
        setErrorMessage(null);
    }

    async function handleUpdateProject(event: FormEvent<HTMLFormElement>, projectId: string) {
        event.preventDefault();
        setErrorMessage(null);

        try {
            await updateProject.mutateAsync({ projectId, project: { name: editedProjectName.trim() } });
            setEditingProjectId(null);
            setEditedProjectName('');
        } catch {
            setErrorMessage('No se pudo actualizar el proyecto. Revisa la conexión e inténtalo de nuevo.');
        }
    }

    async function handleDeleteProject(projectId: string) {
        setErrorMessage(null);

        try {
            await deleteProject.mutateAsync(projectId);
            setConfirmingDeleteProjectId(null);
        } catch {
            setErrorMessage('No se pudo eliminar el proyecto. Revisa la conexión e inténtalo de nuevo.');
        }
    }

    return (
        <div className="project-management">
            <header className="project-management__header">
                <div>
                    <p className="project-management__eyebrow">WORKSPACE / TAREAS</p>
                    <h1>Gestión de proyectos</h1>
                    <p className="project-management__description">
                        Organiza el trabajo de tu equipo en proyectos.
                    </p>
                </div>
                <span className="project-management__index" aria-hidden="true">01 — PROYECTOS</span>
            </header>

            <div className="project-management__workspace">
                <section className="project-management__create" aria-labelledby="project-create-title">
                    <p className="project-management__section-label">NUEVO</p>
                    <h2 id="project-create-title">Crear proyecto</h2>
                    <form onSubmit={handleCreateProject}>
                        <label htmlFor="project-create-name">Nombre del proyecto</label>
                        <input
                            id="project-create-name"
                            autoComplete="off"
                            maxLength={150}
                            required
                            value={newProjectName}
                            onChange={event => setNewProjectName(event.target.value)}
                        />
                        <button
                            type="submit"
                            className="project-management__primary-action"
                            disabled={newProjectName.trim().length === 0 || createProject.isPending}
                        >
                            {createProject.isPending ? 'Guardando…' : 'Crear proyecto'}
                        </button>
                    </form>
                </section>

                <section className="project-management__list" aria-labelledby="project-list-title">
                    <div className="project-management__list-heading">
                        <div>
                            <p className="project-management__section-label">ORGANIZACIÓN</p>
                            <h2 id="project-list-title">Proyectos</h2>
                        </div>
                        {!projectsQuery.isPending && !projectsQuery.isError && (
                            <span className="project-management__count">
                                {projects.length} {projects.length === 1 ? 'proyecto' : 'proyectos'}
                            </span>
                        )}
                    </div>

                    {errorMessage && <p className="project-management__error" role="alert">{errorMessage}</p>}
                    {projectsQuery.isPending && <p className="project-management__feedback" role="status">Cargando proyectos…</p>}
                    {projectsQuery.isError && (
                        <div className="project-management__feedback project-management__feedback--error" role="alert">
                            <span>No se pudieron cargar los proyectos.</span>
                            <button type="button" onClick={() => void projectsQuery.refetch()}>Reintentar</button>
                        </div>
                    )}
                    {!projectsQuery.isPending && !projectsQuery.isError && projects.length === 0 && (
                        <p className="project-management__feedback" role="status">
                            Aún no hay proyectos. Crea uno para poder asignar tareas.
                        </p>
                    )}

                    {projects.length > 0 && (
                        <ul className="project-management__projects">
                            {projects.map(project => (
                                <li className="project-management__project" key={project.id}>
                                    {editingProjectId === project.id ? (
                                        <form
                                            className="project-management__edit-form"
                                            onSubmit={event => void handleUpdateProject(event, project.id)}
                                        >
                                            <label htmlFor={`project-edit-${project.id}`}>
                                                Nuevo nombre de {project.name}
                                            </label>
                                            <input
                                                id={`project-edit-${project.id}`}
                                                autoFocus
                                                maxLength={150}
                                                required
                                                value={editedProjectName}
                                                onChange={event => setEditedProjectName(event.target.value)}
                                            />
                                            <div className="project-management__actions">
                                                <button
                                                    type="submit"
                                                    className="project-management__primary-action"
                                                    disabled={editedProjectName.trim().length === 0 || updateProject.isPending}
                                                >
                                                    {updateProject.isPending ? 'Guardando…' : 'Guardar nombre'}
                                                </button>
                                                <button
                                                    type="button"
                                                    className="project-management__secondary-action"
                                                    onClick={() => {
                                                        setEditingProjectId(null);
                                                        setEditedProjectName('');
                                                    }}
                                                >
                                                    Cancelar
                                                </button>
                                            </div>
                                        </form>
                                    ) : (
                                        <>
                                            <h3>{project.name}</h3>
                                            {confirmingDeleteProjectId === project.id ? (
                                                <div className="project-management__confirmation">
                                                    <p>¿Eliminar «{project.name}»? Las tareas asociadas se conservarán.</p>
                                                    <div className="project-management__actions">
                                                        <button
                                                            type="button"
                                                            className="project-management__delete-action"
                                                            disabled={deleteProject.isPending}
                                                            onClick={() => void handleDeleteProject(project.id)}
                                                        >
                                                            {deleteProject.isPending ? 'Eliminando…' : 'Confirmar eliminación'}
                                                        </button>
                                                        <button
                                                            type="button"
                                                            className="project-management__secondary-action"
                                                            onClick={() => setConfirmingDeleteProjectId(null)}
                                                        >
                                                            Cancelar eliminación
                                                        </button>
                                                    </div>
                                                </div>
                                            ) : (
                                                <div className="project-management__actions">
                                                    <button
                                                        type="button"
                                                        className="project-management__secondary-action"
                                                        aria-label={`Renombrar ${project.name}`}
                                                        onClick={() => beginEdit(project.id, project.name)}
                                                    >
                                                        Renombrar
                                                    </button>
                                                    <button
                                                        type="button"
                                                        className="project-management__delete-action"
                                                        aria-label={`Eliminar ${project.name}`}
                                                        onClick={() => {
                                                            setConfirmingDeleteProjectId(project.id);
                                                            setEditingProjectId(null);
                                                            setErrorMessage(null);
                                                        }}
                                                    >
                                                        Eliminar
                                                    </button>
                                                </div>
                                            )}
                                        </>
                                    )}
                                </li>
                            ))}
                        </ul>
                    )}
                </section>
            </div>
        </div>
    );
}