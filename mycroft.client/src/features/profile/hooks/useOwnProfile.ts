import { useEffect, useState } from 'react';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { ProfileApiError, profileApi } from '../services/profileApi';
import type { OwnProfileResponse } from '../services/profileApi';

/** Loads the authenticated user's profile without deriving personal data from the access token. */
export function useOwnProfile() {
    const { accessToken } = useAuthSession();
    const [data, setData] = useState<OwnProfileResponse | null>(null);
    const [isLoading, setIsLoading] = useState(accessToken !== null);
    const [error, setError] = useState<string | null>(null);
    const [errorStatusCode, setErrorStatusCode] = useState<number | null>(null);
    const [retryCount, setRetryCount] = useState(0);
    const [isSaving, setIsSaving] = useState(false);

    useEffect(() => {
        if (accessToken === null) {
            setData(null);
            setIsLoading(false);
            setError(null);
            setErrorStatusCode(null);
            return;
        }

        const abortController = new AbortController();
        setIsLoading(true);
        setError(null);
        setErrorStatusCode(null);

        profileApi.getOwnProfile(accessToken, abortController.signal)
            .then(setData)
            .catch((requestError: unknown) => {
                if (!abortController.signal.aborted) {
                    setError(requestError instanceof Error
                        ? requestError.message
                        : 'No se pudo cargar el perfil.');
                    setErrorStatusCode(requestError instanceof ProfileApiError
                        ? requestError.statusCode
                        : null);
                }
            })
            .finally(() => {
                if (!abortController.signal.aborted) {
                    setIsLoading(false);
                }
            });

        return () => abortController.abort();
    }, [accessToken, retryCount]);

    async function saveFullName(fullName: string): Promise<OwnProfileResponse> {
        if (accessToken === null) {
            throw new Error('La sesión no está activa.');
        }

        setIsSaving(true);
        try {
            const updatedProfile = await profileApi.updateOwnProfile(accessToken, { fullName });
            setData(updatedProfile);
            setError(null);
            return updatedProfile;
        } finally {
            setIsSaving(false);
        }
    }

    return {
        data,
        isLoading,
        error,
        errorStatusCode,
        isSaving,
        saveFullName,
        retry: () => setRetryCount(count => count + 1),
    };
}