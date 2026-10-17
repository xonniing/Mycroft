import { useEffect, useState } from 'react';
import { IdentityApiError, identityApi } from '../services/identityApi';
import type { AuthFlowStage } from '../types/auth';

const RESEND_DELAY_SECONDS = 60;

function getErrorMessage(error: unknown, fallbackMessage: string): string {
    return error instanceof IdentityApiError ? error.message : fallbackMessage;
}

export function useAuthFlow() {
    const [stage, setStage] = useState<AuthFlowStage>('credentials');
    const [challengeId, setChallengeId] = useState<string | null>(null);
    const [accessToken, setAccessToken] = useState<string | null>(null);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [isPending, setIsPending] = useState(false);
    const [resendInSeconds, setResendInSeconds] = useState(0);

    useEffect(() => {
        if (stage !== 'otp' || resendInSeconds === 0) {
            return;
        }

        const timer = window.setTimeout(() => {
            setResendInSeconds((seconds) => Math.max(0, seconds - 1));
        }, 1000);

        return () => window.clearTimeout(timer);
    }, [resendInSeconds, stage]);

    async function login(email: string, password: string): Promise<boolean> {
        setErrorMessage(null);
        setIsPending(true);

        try {
            const response = await identityApi.login({ email, password });
            setChallengeId(response.challengeId);
            setResendInSeconds(RESEND_DELAY_SECONDS);
            setStage('otp');
            return true;
        } catch (error: unknown) {
            setErrorMessage(getErrorMessage(error, 'No se pudo iniciar sesión. Inténtalo de nuevo.'));
            return false;
        } finally {
            setIsPending(false);
        }
    }

    async function verifyOtp(code: string): Promise<boolean> {
        if (challengeId === null) {
            setErrorMessage('Inicia sesión de nuevo para solicitar otro código.');
            return false;
        }

        setErrorMessage(null);
        setIsPending(true);

        try {
            const response = await identityApi.verifyOtp({ challengeId, code });
            setAccessToken(response.accessToken);
            setChallengeId(null);
            setResendInSeconds(0);
            setStage('authenticated');
            return true;
        } catch (error: unknown) {
            setErrorMessage(getErrorMessage(error, 'No se pudo verificar el código. Inténtalo de nuevo.'));
            return false;
        } finally {
            setIsPending(false);
        }
    }

    async function resendOtp(): Promise<boolean> {
        if (challengeId === null) {
            setErrorMessage('Inicia sesión de nuevo para solicitar otro código.');
            return false;
        }

        setErrorMessage(null);
        setIsPending(true);

        try {
            const response = await identityApi.resendOtp({ challengeId });
            setChallengeId(response.challengeId);
            setResendInSeconds(RESEND_DELAY_SECONDS);
            return true;
        } catch (error: unknown) {
            setErrorMessage(getErrorMessage(error, 'No se pudo enviar un nuevo código. Inténtalo más tarde.'));
            return false;
        } finally {
            setIsPending(false);
        }
    }

    function reset(): void {
        setStage('credentials');
        setChallengeId(null);
        setAccessToken(null);
        setErrorMessage(null);
        setResendInSeconds(0);
    }

    return {
        stage,
        accessToken,
        errorMessage,
        isPending,
        resendInSeconds,
        login,
        verifyOtp,
        resendOtp,
        reset,
    };
}