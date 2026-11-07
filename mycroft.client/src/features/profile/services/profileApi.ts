import type { OwnProfileResponse, UpdateOwnProfileRequest } from '../types/profileDto';

export type { OwnProfileResponse, UpdateOwnProfileRequest } from '../types/profileDto';

const PROFILE_PATH = '/api/v1/profile';

export class ProfileApiError extends Error {
    readonly statusCode: number;

    constructor(statusCode: number, message: string) {
        super(message);
        this.statusCode = statusCode;
        this.name = 'ProfileApiError';
    }
}

export const profileApi = {
    /** Loads the authenticated user's own profile from the profile endpoint. */
    async getOwnProfile(accessToken: string, signal?: AbortSignal): Promise<OwnProfileResponse> {
        try {
            const response = await fetch(PROFILE_PATH, {
                headers: { Authorization: `Bearer ${accessToken}` },
                signal,
            });

            if (!response.ok) {
                throw new ProfileApiError(response.status, 'No se pudo cargar el perfil.');
            }

            const profile: unknown = await response.json();
            if (typeof profile !== 'object' || profile === null || !('fullName' in profile)
                || typeof profile.fullName !== 'string' || !('email' in profile)
                || typeof profile.email !== 'string') {
                throw new ProfileApiError(response.status, 'No se pudo cargar el perfil.');
            }

            return { fullName: profile.fullName, email: profile.email };
        } catch (error: unknown) {
            if (error instanceof ProfileApiError) {
                throw error;
            }

            throw new ProfileApiError(0, 'No se pudo cargar el perfil.');
        }
    },

    /** Updates only the authenticated user's full name. */
    async updateOwnProfile(
        accessToken: string,
        request: UpdateOwnProfileRequest,
        signal?: AbortSignal,
    ): Promise<OwnProfileResponse> {
        try {
            const response = await fetch(PROFILE_PATH, {
                method: 'PATCH',
                headers: {
                    Authorization: `Bearer ${accessToken}`,
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ fullName: request.fullName }),
                signal,
            });

            if (!response.ok) {
                throw new ProfileApiError(response.status, 'No se pudo guardar el perfil.');
            }

            const profile: unknown = await response.json();
            if (typeof profile !== 'object' || profile === null || !('fullName' in profile)
                || typeof profile.fullName !== 'string' || !('email' in profile)
                || typeof profile.email !== 'string') {
                throw new ProfileApiError(response.status, 'No se pudo guardar el perfil.');
            }

            return { fullName: profile.fullName, email: profile.email };
        } catch (error: unknown) {
            if (error instanceof ProfileApiError) {
                throw error;
            }

            throw new ProfileApiError(0, 'No se pudo guardar el perfil.');
        }
    },
};