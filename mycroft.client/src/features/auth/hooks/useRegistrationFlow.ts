import { useRef, useState } from 'react';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { identityApi } from '../services/identityApi';
import {
    REGISTRATION_ERROR_MESSAGE,
    RegistrationApiError,
    registrationApi,
} from '../services/registrationApi';
import type { RegistrationRequest } from '../types/registration';

const EMAIL_ALREADY_REGISTERED_MESSAGE = 'Este correo ya está registrado.';
const AUTO_LOGIN_FAILURE_MESSAGE = 'La cuenta se creó, pero no se pudo iniciar sesión.';

export function useRegistrationFlow() {
    const { setAccessToken } = useAuthSession();
    const isSubmissionInProgress = useRef(false);
    const isRegistrationCompleted = useRef(false);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [isPending, setIsPending] = useState(false);
    const [isSuccess, setIsSuccess] = useState(false);
    const [isAutoLoginFailed, setIsAutoLoginFailed] = useState(false);
    const [pendingStage, setPendingStage] = useState<'registration' | 'autoLogin' | null>(null);

    async function submitRegistration(request: RegistrationRequest): Promise<boolean> {
        if (isSubmissionInProgress.current || isRegistrationCompleted.current) {
            return false;
        }

        isSubmissionInProgress.current = true;
        setErrorMessage(null);
        setIsSuccess(false);
        setIsAutoLoginFailed(false);
        setIsPending(true);
        setPendingStage('registration');

        try {
            const result = await registrationApi.register(request);
            if (result === 'emailAlreadyRegistered') {
                setErrorMessage(EMAIL_ALREADY_REGISTERED_MESSAGE);
                return false;
            }

            isRegistrationCompleted.current = true;
            setPendingStage('autoLogin');

            try {
                const authentication = await identityApi.login({
                    email: request.email,
                    password: request.password,
                });
                setAccessToken(authentication.accessToken);
                setIsSuccess(true);
                return true;
            } catch {
                setErrorMessage(AUTO_LOGIN_FAILURE_MESSAGE);
                setIsAutoLoginFailed(true);
                return false;
            }
        } catch (error: unknown) {
            setErrorMessage(error instanceof RegistrationApiError ? error.message : REGISTRATION_ERROR_MESSAGE);
            return false;
        } finally {
            isSubmissionInProgress.current = false;
            setPendingStage(null);
            setIsPending(false);
        }
    }

    return {
        errorMessage,
        isPending,
        isSuccess,
        isAutoLoginFailed,
        pendingStage,
        submitRegistration,
    };
}