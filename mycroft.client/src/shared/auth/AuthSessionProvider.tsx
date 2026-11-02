import { useState } from 'react';
import type { PropsWithChildren } from 'react';
import { AuthSessionContext } from './AuthSessionContext';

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
                setAccessToken,
                logout,
            }}
        >
            {children}
        </AuthSessionContext.Provider>
    );
}