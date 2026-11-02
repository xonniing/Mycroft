import { createContext, useContext } from 'react';

interface AuthSessionContextValue {
    accessToken: string | null;
    isAuthenticated: boolean;
    setAccessToken: (accessToken: string) => void;
    logout: () => void;
}

export const AuthSessionContext = createContext<AuthSessionContextValue | null>(null);

export function useAuthSession(): AuthSessionContextValue {
    const session = useContext(AuthSessionContext);

    if (session === null) {
        throw new Error('useAuthSession must be used within an AuthSessionProvider.');
    }

    return session;
}