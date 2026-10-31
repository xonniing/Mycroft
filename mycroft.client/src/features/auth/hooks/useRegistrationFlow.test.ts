import { act, renderHook } from '@testing-library/react';
import { createElement, type PropsWithChildren } from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider, useAuthSession } from '../../../shared/auth/AuthSessionProvider';
import { IdentityApiError, identityApi } from '../services/identityApi';
import { REGISTRATION_ERROR_MESSAGE, RegistrationApiError, registrationApi } from '../services/registrationApi';
import { useRegistrationFlow } from './useRegistrationFlow';

const registrationRequest = {
    fullName: 'Ada Lovelace',
    email: 'ada@example.com',
    password: 'Strong!Pass1',
};

function createWrapper() {
    return function Wrapper({ children }: PropsWithChildren) {
        return createElement(AuthSessionProvider, null, children);
    };
}

describe('useRegistrationFlow', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
    });

    it('registers then authenticates and stores the access token in the shared session', async () => {
        let resolveRegistration: () => void = () => undefined;
        let resolveLogin: (response: { accessToken: string }) => void = () => undefined;
        vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
        }));
        const login = vi.spyOn(identityApi, 'login').mockReturnValue(new Promise((resolve) => {
            resolveLogin = resolve;
        }));
        const { result } = renderHook(
            () => ({ flow: useRegistrationFlow(), session: useAuthSession() }),
            { wrapper: createWrapper() },
        );

        let submission: Promise<boolean>;
        await act(async () => {
            submission = result.current.flow.submitRegistration(registrationRequest);
        });

        expect(result.current.flow.isPending).toBe(true);
        expect(result.current.flow.isSuccess).toBe(false);
        expect(result.current.session.isAuthenticated).toBe(false);
        expect(registrationApi.register).toHaveBeenCalledWith(registrationRequest);
        expect(login).not.toHaveBeenCalled();

        await act(async () => {
            resolveRegistration();
        });

        expect(login).toHaveBeenCalledWith({ email: registrationRequest.email, password: registrationRequest.password });
        expect(result.current.flow.isPending).toBe(true);
        expect(result.current.session.isAuthenticated).toBe(false);

        await act(async () => {
            resolveLogin({ accessToken: 'session-token' });
            await submission;
        });

        expect(result.current.flow.isPending).toBe(false);
        expect(result.current.flow.isSuccess).toBe(true);
        expect(result.current.flow.errorMessage).toBeNull();
        expect(result.current.session.accessToken).toBe('session-token');
    });

    it('does not attempt login when registration fails', async () => {
        vi.spyOn(registrationApi, 'register').mockRejectedValue(new RegistrationApiError(400, REGISTRATION_ERROR_MESSAGE));
        const login = vi.spyOn(identityApi, 'login');
        const { result } = renderHook(() => useRegistrationFlow(), { wrapper: createWrapper() });

        let succeeded = true;
        await act(async () => {
            succeeded = await result.current.submitRegistration(registrationRequest);
        });

        expect(succeeded).toBe(false);
        expect(result.current.errorMessage).toBe(REGISTRATION_ERROR_MESSAGE);
        expect(result.current.isPending).toBe(false);
        expect(result.current.isSuccess).toBe(false);
        expect(login).not.toHaveBeenCalled();
    });

    it('shows the generic unauthorized error without creating a session when login fails', async () => {
        vi.spyOn(registrationApi, 'register').mockResolvedValue();
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        const { result } = renderHook(
            () => ({ flow: useRegistrationFlow(), session: useAuthSession() }),
            { wrapper: createWrapper() },
        );

        await act(async () => {
            await result.current.flow.submitRegistration(registrationRequest);
        });

        expect(result.current.flow.errorMessage).toBe('Usuario no autorizado');
        expect(result.current.flow.isSuccess).toBe(false);
        expect(result.current.session.isAuthenticated).toBe(false);
        expect(result.current.session.accessToken).toBeNull();
    });

    it('maps unexpected login failures to a generic login message', async () => {
        vi.spyOn(registrationApi, 'register').mockResolvedValue();
        vi.spyOn(identityApi, 'login').mockRejectedValue(new Error('private server detail'));
        const { result } = renderHook(() => useRegistrationFlow(), { wrapper: createWrapper() });

        await act(async () => {
            await result.current.submitRegistration(registrationRequest);
        });

        expect(result.current.errorMessage).toBe('No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
        expect(result.current.errorMessage).not.toContain('private server detail');
    });
});