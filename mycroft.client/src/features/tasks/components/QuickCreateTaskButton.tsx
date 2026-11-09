import { useRef, useState } from 'react';
import { CreateTaskModal } from './CreateTaskModal';
import './CreateTaskModal.css';

export function QuickCreateTaskButton() {
    const [isOpen, setIsOpen] = useState(false);
    const [showSuccess, setShowSuccess] = useState(false);
    const buttonRef = useRef<HTMLButtonElement>(null);

    function closeModal() {
        setIsOpen(false);
        requestAnimationFrame(() => buttonRef.current?.focus());
    }

    return (
        <>
            <button
                ref={buttonRef}
                className="quick-create-button"
                type="button"
                onClick={() => {
                    setShowSuccess(false);
                    setIsOpen(true);
                }}
            >
                <span aria-hidden="true">+</span>
                Nueva tarea
            </button>
            {isOpen && (
                <CreateTaskModal
                    onCancel={closeModal}
                    onCreated={() => {
                        setIsOpen(false);
                        setShowSuccess(true);
                        requestAnimationFrame(() => buttonRef.current?.focus());
                    }}
                />
            )}
            {showSuccess && (
                <div className="private-toast" role="status" aria-live="polite">
                    <span>Tarea creada</span>
                    <button
                        type="button"
                        aria-label="Cerrar notificación de tarea creada"
                        onClick={() => setShowSuccess(false)}
                    >
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
            )}
        </>
    );
}