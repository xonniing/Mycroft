import { useState } from 'react';
import {
    REGISTRATION_ERROR_MESSAGE,
    RegistrationApiError,
    registrationApi,
} from '../services/registrationApi';
import type { RegistrationRequest } from '../types/registration';

export function useRegistrationFlow() {
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [isPending, setIsPending] = useState(false);
    const [isSuccess, setIsSuccess] = useState(false);

    async function submitRegistration(request: RegistrationRequest): Promise<boolean> {
        setErrorMessage(null);
        setIsSuccess(false);
        setIsPending(true);

        try {
            await registrationApi.register(request);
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