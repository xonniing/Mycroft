import { act, renderHook } from '@testing-library/react';
import { createElement, type PropsWithChildren } from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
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

    it('keeps loading continuously through registration and auto-login, then stores the token in memory', async () => {
        let resolveRegistration: (result: 'created' | 'emailAlreadyRegistered') => void = () => undefined;
        vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
        }));
        let resolveLogin: (response: { accessToken: string }) => void = () => undefined;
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
            resolveRegistration('created');
            await Promise.resolve();
        });

        expect(login).toHaveBeenCalledTimes(1);
        expect(login).toHaveBeenCalledWith({ email: registrationRequest.email, password: registrationRequest.password });
        expect(result.current.flow.isPending).toBe(true);
        expect(result.current.session.isAuthenticated).toBe(false);

        await act(async () => {
            resolveLogin({ accessToken: 'session-token' });
            await submission;
        });

        expect(result.current.flow.isPending).toBe(false);
        expect(result.current.flow.isSuccess).toBe(true);
        expect(result.current.flow.isAutoLoginFailed).toBe(false);
        expect(result.current.flow.errorMessage).toBeNull();
        expect(result.current.session.isAuthenticated).toBe(true);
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

    it('shows the duplicate message without authenticating or creating a session', async () => {
        vi.spyOn(registrationApi, 'register').mockResolvedValue('emailAlreadyRegistered');
        const login = vi.spyOn(identityApi, 'login');
        const { result } = renderHook(
            () => ({ flow: useRegistrationFlow(), session: useAuthSession() }),
            { wrapper: createWrapper() },
        );

        let succeeded = true;
        await act(async () => {
            succeeded = await result.current.flow.submitRegistration(registrationRequest);
        });

        expect(succeeded).toBe(false);
        expect(result.current.flow.errorMessage).toBe('Este correo ya está registrado.');
        expect(result.current.flow.isPending).toBe(false);
        expect(result.current.flow.isSuccess).toBe(false);
        expect(result.current.flow.isAutoLoginFailed).toBe(false);
        expect(result.current.flow.isAutoLoginFailed).toBe(false);
        expect(login).not.toHaveBeenCalled();
        expect(result.current.session.isAuthenticated).toBe(false);
        expect(result.current.session.accessToken).toBeNull();
    });

    it('does not retry registration or create a session when auto-login fails', async () => {
        const register = vi.spyOn(registrationApi, 'register').mockResolvedValue('created');
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(0, 'Login unavailable'));
        const { result } = renderHook(
            () => ({ flow: useRegistrationFlow(), session: useAuthSession() }),
            { wrapper: createWrapper() },
        );

        let succeeded = true;
        await act(async () => {
            succeeded = await result.current.flow.submitRegistration(registrationRequest);
        });

        expect(succeeded).toBe(false);
        expect(register).toHaveBeenCalledTimes(1);
        expect(result.current.flow.isPending).toBe(false);
        expect(result.current.flow.isSuccess).toBe(false);
        expect(result.current.flow.isAutoLoginFailed).toBe(true);
        expect(result.current.flow.errorMessage).toBe('La cuenta se creó, pero no se pudo iniciar sesión.');
        expect(result.current.session.isAuthenticated).toBe(false);
        expect(result.current.session.accessToken).toBeNull();

        await act(async () => {
            succeeded = await result.current.flow.submitRegistration(registrationRequest);
        });

        expect(succeeded).toBe(false);
        expect(register).toHaveBeenCalledTimes(1);
    });

    it('ignores a second registration submitted while the first request is pending', async () => {
        let resolveRegistration: (result: 'created' | 'emailAlreadyRegistered') => void = () => undefined;
        const register = vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
        }));
        const login = vi.spyOn(identityApi, 'login').mockResolvedValue({ accessToken: 'session-token' });
        const { result } = renderHook(() => useRegistrationFlow(), { wrapper: createWrapper() });

        let firstSubmission!: Promise<boolean>;
        let secondSubmission!: Promise<boolean>;
        act(() => {
            firstSubmission = result.current.submitRegistration(registrationRequest);
            secondSubmission = result.current.submitRegistration(registrationRequest);
        });

        expect(register).toHaveBeenCalledTimes(1);
        expect(result.current.isPending).toBe(true);
        await expect(secondSubmission).resolves.toBe(false);

        await act(async () => {
            resolveRegistration('emailAlreadyRegistered');
            await firstSubmission;
        });

        expect(result.current.isPending).toBe(false);
        expect(login).not.toHaveBeenCalled();
    });

});