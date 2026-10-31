import { createContext, useContext, useState } from 'react';
import type { PropsWithChildren } from 'react';

interface AuthSessionContextValue {
    accessToken: string | null;
    isAuthenticated: boolean;
    setAccessToken: (accessToken: string) => void;
    logout: () => void;
}

const AuthSessionContext = createContext<AuthSessionContextValue | null>(null);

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

export function useAuthSession(): AuthSessionContextValue {
    const session = useContext(AuthSessionContext);

    if (session === null) {
        throw new Error('useAuthSession must be used within an AuthSessionProvider.');
    }

    return session;
}