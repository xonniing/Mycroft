import { useState } from 'react';
import {
    REGISTRATION_ERROR_MESSAGE,
    RegistrationApiError,
    registrationApi,
} from '../services/registrationApi';
import { IdentityApiError, identityApi } from '../services/identityApi';
import type { RegistrationRequest } from '../types/registration';
import { useAuthSession } from '../../../shared/auth/AuthSessionProvider';

const LOGIN_ERROR_MESSAGE = 'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.';

export function useRegistrationFlow() {
    const { setAccessToken } = useAuthSession();
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [isPending, setIsPending] = useState(false);
    const [isSuccess, setIsSuccess] = useState(false);

    async function submitRegistration(request: RegistrationRequest): Promise<boolean> {
        setErrorMessage(null);
        setIsSuccess(false);
        setIsPending(true);

        try {
            await registrationApi.register(request);
            try {
                const response = await identityApi.login({
                    email: request.email,
                    password: request.password,
                });
                setAccessToken(response.accessToken);
            } catch (error: unknown) {
                setErrorMessage(error instanceof IdentityApiError ? error.message : LOGIN_ERROR_MESSAGE);
                return false;
            }

            setIsSuccess(true);
            return true;
        } catch (error: unknown) {
            setErrorMessage(error instanceof RegistrationApiError ? error.message : REGISTRATION_ERROR_MESSAGE);
            return false;
        } finally {
            setIsPending(false);
        }
    }

    return {
        errorMessage,
        isPending,
        isSuccess,
        submitRegistration,
    };
}