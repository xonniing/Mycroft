import { createContext, useContext } from 'react';

export type UserRole = 1 | 2 | 3;

interface AuthSessionContextValue {
    accessToken: string | null;
    isAuthenticated: boolean;
    role: UserRole | null;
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