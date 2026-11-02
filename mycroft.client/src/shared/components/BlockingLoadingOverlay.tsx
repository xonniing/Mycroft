import './BlockingLoadingOverlay.css';

interface BlockingLoadingOverlayProps {
    isVisible: boolean;
    message: string;
}

export function BlockingLoadingOverlay({ isVisible, message }: BlockingLoadingOverlayProps) {
    if (!isVisible) {
        return null;
    }

    return (
        <div className="blocking-loading-overlay">
            <div className="blocking-loading-overlay__content" role="status" aria-live="polite">
                <span className="blocking-loading-overlay__spinner" aria-hidden="true" />
                <span>{message}</span>
            </div>
        </div>
    );
}