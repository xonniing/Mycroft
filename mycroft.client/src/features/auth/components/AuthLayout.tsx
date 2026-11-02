import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { BlockingLoadingOverlay } from '../../../shared/components/BlockingLoadingOverlay';
import './AuthLayout.css';

interface AuthLayoutProps {
    children: ReactNode;
    isLoading?: boolean;
    loadingMessage?: string;
}

export function AuthLayout({
    children,
    isLoading = false,
    loadingMessage = 'Procesando solicitud…',
}: AuthLayoutProps) {
    return (
        <main className="auth-page">
            <div className="auth-layout" inert={isLoading} aria-hidden={isLoading || undefined}>
                <Link className="auth-brand" to="/" aria-label="Mycroft, inicio">
                    <span className="auth-brand-mark" aria-hidden="true">M</span>
                    <span>MYCROFT</span>
                </Link>
                {children}
            </div>
            <BlockingLoadingOverlay isVisible={isLoading} message={loadingMessage} />
        </main>
    );
}