import { useRef, useState } from 'react';
import { IdentityApiError, identityApi } from '../services/identityApi';
import type { AuthFlowStage } from '../types/auth';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';

function getErrorMessage(error: unknown, fallbackMessage: string): string {
    return error instanceof IdentityApiError ? error.message : fallbackMessage;
}

export function useAuthFlow() {
    const { accessToken, setAccessToken, logout } = useAuthSession();
    const isLoginInProgress = useRef(false);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [isPending, setIsPending] = useState(false);
    const stage: AuthFlowStage = accessToken === null ? 'credentials' : 'authenticated';

    async function login(email: string, password: string): Promise<boolean> {
        if (isLoginInProgress.current) {
            return false;
        }

        isLoginInProgress.current = true;
        setErrorMessage(null);
        setIsPending(true);

        try {
            const response = await identityApi.login({ email, password });
            setAccessToken(response.accessToken);
            return true;
        } catch (error: unknown) {
            setErrorMessage(getErrorMessage(error, 'No se pudo iniciar sesión. Inténtalo de nuevo.'));
            return false;
        } finally {
            isLoginInProgress.current = false;
            setIsPending(false);
        }
    }

    function reset(): void {
        logout();
        setErrorMessage(null);
    }

    return {
        stage,
        accessToken,
        errorMessage,
        isPending,
        login,
        reset,
    };
}