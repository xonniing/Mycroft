import { useRef, type KeyboardEvent, type MouseEvent } from 'react';
import './TaskEditModal.css';

interface TaskEditModalProps {
    taskTitle: string;
    onClose: () => void;
}

/** Opens a task-specific edit dialog without changing or saving task data. */
export function TaskEditModal({ taskTitle, onClose }: TaskEditModalProps) {
    const closeButtonRef = useRef<HTMLButtonElement>(null);

    function handleKeyDown(event: KeyboardEvent<HTMLElement>): void {
        if (event.key === 'Escape') {
            event.preventDefault();
            onClose();
            return;
        }

        if (event.key === 'Tab') {
            event.preventDefault();
            closeButtonRef.current?.focus();
        }
    }

    function handleOverlayMouseDown(event: MouseEvent<HTMLDivElement>): void {
        if (event.target === event.currentTarget) {
            onClose();
        }
    }

    return (
        <div
            className="task-edit-overlay"
            onMouseDown={handleOverlayMouseDown}
        >
            <section
                className="task-edit-modal"
                role="dialog"
                aria-modal="true"
                aria-labelledby="task-edit-title"
                onKeyDown={handleKeyDown}
            >
                <header className="task-edit-modal__header">
                    <div>
                        <p className="task-edit-modal__eyebrow">TAREAS</p>
                        <h2 id="task-edit-title">Editar tarea</h2>
                    </div>
                    <button
                        ref={closeButtonRef}
                        className="task-edit-modal__close"
                        type="button"
                        aria-label="Cerrar modal de edición"
                        autoFocus
                        onClick={onClose}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </header>
                <p className="task-edit-modal__task-title">{taskTitle}</p>
            </section>
        </div>
    );
}