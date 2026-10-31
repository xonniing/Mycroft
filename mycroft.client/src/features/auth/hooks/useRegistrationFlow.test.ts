import { act, renderHook } from '@testing-library/react';
import { createElement, type PropsWithChildren } from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionProvider, useAuthSession } from '../../../shared/auth/AuthSessionProvider';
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

    it('exposes loading and success without creating an authenticated session', async () => {
        let resolveRegistration: () => void = () => undefined;
        vi.spyOn(registrationApi, 'register').mockReturnValue(new Promise((resolve) => {
            resolveRegistration = resolve;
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

        await act(async () => {
            resolveRegistration();
            await submission;
        });

        expect(result.current.flow.isPending).toBe(false);
        expect(result.current.flow.isSuccess).toBe(true);
        expect(result.current.flow.errorMessage).toBeNull();
        expect(result.current.session.accessToken).toBeNull();
    });

    it('exposes validation failures through the generic message', async () => {
        vi.spyOn(registrationApi, 'register').mockRejectedValue(new RegistrationApiError(400, REGISTRATION_ERROR_MESSAGE));
        const { result } = renderHook(() => useRegistrationFlow());

        let succeeded = true;
        await act(async () => {
            succeeded = await result.current.submitRegistration(registrationRequest);
        });

        expect(succeeded).toBe(false);
        expect(result.current.errorMessage).toBe(REGISTRATION_ERROR_MESSAGE);
        expect(result.current.isPending).toBe(false);
        expect(result.current.isSuccess).toBe(false);
    });

    it('maps unexpected failures to the same generic message', async () => {
        vi.spyOn(registrationApi, 'register').mockRejectedValue(new Error('private server detail'));
        const { result } = renderHook(() => useRegistrationFlow());

        await act(async () => {
            await result.current.submitRegistration(registrationRequest);
        });

        expect(result.current.errorMessage).toBe(REGISTRATION_ERROR_MESSAGE);
        expect(result.current.errorMessage).not.toContain('private server detail');
    });
});