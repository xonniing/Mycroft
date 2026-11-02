import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { BlockingLoadingOverlay } from './BlockingLoadingOverlay';

describe('BlockingLoadingOverlay', () => {
    it('announces the current operation accessibly while visible', () => {
        render(<BlockingLoadingOverlay isVisible message="Iniciando sesión…" />);

        expect(screen.getByRole('status')).toHaveTextContent('Iniciando sesión…');
        expect(screen.getByRole('status')).toHaveAttribute('aria-live', 'polite');
        expect(document.querySelector('.blocking-loading-overlay')).toBeInTheDocument();
    });

    it('removes the overlay when loading ends', () => {
        const { rerender } = render(<BlockingLoadingOverlay isVisible={false} message="Procesando…" />);

        expect(screen.queryByRole('status')).not.toBeInTheDocument();

        rerender(<BlockingLoadingOverlay isVisible message="Procesando…" />);
        expect(screen.getByRole('status')).toHaveTextContent('Procesando…');

        rerender(<BlockingLoadingOverlay isVisible={false} message="Procesando…" />);
        expect(screen.queryByRole('status')).not.toBeInTheDocument();
    });
});