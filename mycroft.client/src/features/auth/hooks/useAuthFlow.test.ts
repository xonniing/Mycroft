import { act, renderHook } from '@testing-library/react';
import { createElement, type PropsWithChildren } from 'react';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider } from '../../../shared/auth/AuthSessionProvider';
import { IdentityApiError, identityApi } from '../services/identityApi';
import { useAuthFlow } from './useAuthFlow';

function createWrapper() {
    return function Wrapper({ children }: PropsWithChildren) {
        return createElement(AuthSessionProvider, null, children);
    };
}

describe('useAuthFlow', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
    });

    afterEach(() => {
        vi.useRealTimers();
    });

    it('stores the access token in the shared session after a successful login', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ accessToken: 'session-token' });
        const { result } = renderHook(() => useAuthFlow(), { wrapper: createWrapper() });

        let loginSucceeded = false;
        await act(async () => {
            loginSucceeded = await result.current.login('person@example.com', 'password');
        });

        expect(loginSucceeded).toBe(true);
        expect(identityApi.login).toHaveBeenCalledWith({ email: 'person@example.com', password: 'password' });
        expect(result.current.stage).toBe('authenticated');
        expect(result.current.accessToken).toBe('session-token');
        expect(result.current.isPending).toBe(false);
    });

    it('shows the generic API error and does not create a session after unauthorized login', async () => {
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        const { result } = renderHook(() => useAuthFlow(), { wrapper: createWrapper() });

        let loginSucceeded = true;
        await act(async () => {
            loginSucceeded = await result.current.login('person@example.com', 'wrong');
        });

        expect(loginSucceeded).toBe(false);
        expect(result.current.stage).toBe('credentials');
        expect(result.current.errorMessage).toBe('Usuario no autorizado');
        expect(result.current.isPending).toBe(false);
    });

    it('clears pending state and does not create a session after a timed-out request', async () => {
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(
            0,
            'No se pudo iniciar sesión. Inténtalo de nuevo más tarde.',
        ));
        const { result } = renderHook(() => useAuthFlow(), { wrapper: createWrapper() });

        let loginSucceeded = true;
        await act(async () => {
            loginSucceeded = await result.current.login('person@example.com', 'password');
        });

        expect(loginSucceeded).toBe(false);
        expect(result.current.stage).toBe('credentials');
        expect(result.current.errorMessage).toBe('No se pudo iniciar sesión. Inténtalo de nuevo más tarde.');
        expect(result.current.isPending).toBe(false);
        expect(result.current.accessToken).toBeNull();
    });

    it('ignores a second login submitted before the first request settles', async () => {
        let resolveLogin: (response: { accessToken: string }) => void = () => undefined;
        const login = vi.spyOn(identityApi, 'login').mockReturnValue(new Promise((resolve) => {
            resolveLogin = resolve;
        }));
        const { result } = renderHook(() => useAuthFlow(), { wrapper: createWrapper() });

        let firstSubmission!: Promise<boolean>;
        let secondSubmission!: Promise<boolean>;
        act(() => {
            firstSubmission = result.current.login('person@example.com', 'password');
            secondSubmission = result.current.login('person@example.com', 'password');
        });

        expect(login).toHaveBeenCalledTimes(1);
        expect(result.current.isPending).toBe(true);
        await expect(secondSubmission).resolves.toBe(false);

        await act(async () => {
            resolveLogin({ accessToken: 'session-token' });
            await firstSubmission;
        });

        expect(result.current.isPending).toBe(false);
        expect(result.current.accessToken).toBe('session-token');
    });

    it('preserves API errors and clears the shared session on reset', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ accessToken: 'session-token' });
        const { result } = renderHook(() => useAuthFlow(), { wrapper: createWrapper() });

        await act(async () => {
            await result.current.login('person@example.com', 'password');
        });
        expect(result.current.accessToken).toBe('session-token');

        act(() => result.current.reset());

        expect(result.current.stage).toBe('credentials');
        expect(result.current.accessToken).toBeNull();
        expect(result.current.errorMessage).toBeNull();
    });
});