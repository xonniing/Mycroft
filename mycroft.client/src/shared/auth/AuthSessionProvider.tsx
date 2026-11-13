import { useState } from 'react';
import type { PropsWithChildren } from 'react';
import { AuthSessionContext, type UserRole } from './AuthSessionContext';

function getRoleFromAccessToken(accessToken: string | null): UserRole | null {
    if (accessToken === null) {
        return null;
    }

    const encodedPayload = accessToken.split('.')[1];
    if (encodedPayload === undefined) {
        return null;
    }

    try {
        const base64Payload = encodedPayload
            .replace(/-/g, '+')
            .replace(/_/g, '/')
            .padEnd(Math.ceil(encodedPayload.length / 4) * 4, '=');
        const payload: unknown = JSON.parse(atob(base64Payload));
        if (typeof payload !== 'object' || payload === null || Array.isArray(payload)) {
            return null;
        }

        const role = (payload as Record<string, unknown>).Role;
        if (role === '1' || role === 1) return 1;
        if (role === '2' || role === 2) return 2;
        if (role === '3' || role === 3) return 3;
        return null;
    } catch {
        return null;
    }
}

export function AuthSessionProvider({ children }: PropsWithChildren) {
    const [accessToken, setAccessToken] = useState<string | null>(null);

    function logout(): void {
        setAccessToken(null);
    }

    return (
        <AuthSessionContext.Provider
            value={{
                accessToken,
                isAuthenticated: accessToken !== null,
                role: getRoleFromAccessToken(accessToken),
                setAccessToken,
                logout,
            }}
        >
            {children}
        </AuthSessionContext.Provider>
    );
}