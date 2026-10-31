import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import './AuthLayout.css';

interface AuthLayoutProps {
    children: ReactNode;
}

export function AuthLayout({ children }: AuthLayoutProps) {
    return (
        <main className="auth-page">
            <div className="auth-layout">
                <Link className="auth-brand" to="/" aria-label="Mycroft, inicio">
                    <span className="auth-brand-mark" aria-hidden="true">M</span>
                    <span>MYCROFT</span>
                </Link>
                {children}
            </div>
        </main>
    );
}