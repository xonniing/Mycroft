import { Link, useParams } from 'react-router-dom';

export function TaskHistoryPlaceholderPage() {
    const { taskId } = useParams();

    return (
        <section className="private-placeholder" aria-labelledby="task-history-title">
            <p>TAREA {taskId}</p>
            <h1 id="task-history-title">Historial de actividad</h1>
            <p>Próximamente</p>
            <Link to="/tasks">Volver a tareas</Link>
        </section>
    );
}