import { act, renderHook } from '@testing-library/react';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { IdentityApiError, identityApi } from '../services/identityApi';
import { useAuthFlow } from './useAuthFlow';

describe('useAuthFlow', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
    });

    afterEach(() => {
        vi.useRealTimers();
    });

    it('moves from credentials to OTP after a successful login', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        const { result } = renderHook(() => useAuthFlow());

        let loginSucceeded = false;
        await act(async () => {
            loginSucceeded = await result.current.login('person@example.com', 'password');
        });

        expect(loginSucceeded).toBe(true);
        expect(result.current.stage).toBe('otp');
        expect(result.current.resendInSeconds).toBe(60);
        expect(result.current.accessToken).toBeNull();
        expect(result.current.isPending).toBe(false);
    });

    it('shows the API error and stays on credentials after failed login', async () => {
        vi.spyOn(identityApi, 'login').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        const { result } = renderHook(() => useAuthFlow());

        let loginSucceeded = true;
        await act(async () => {
            loginSucceeded = await result.current.login('person@example.com', 'wrong');
        });

        expect(loginSucceeded).toBe(false);
        expect(result.current.stage).toBe('credentials');
        expect(result.current.errorMessage).toBe('Usuario no autorizado');
        expect(result.current.isPending).toBe(false);
    });

    it('verifies the challenge and keeps the access token only in hook state', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        const verifyOtp = vi.spyOn(identityApi, 'verifyOtp').mockResolvedValue({ accessToken: 'session-token' });
        const { result } = renderHook(() => useAuthFlow());

        await act(async () => {
            await result.current.login('person@example.com', 'password');
        });
        let verificationSucceeded = false;
        await act(async () => {
            verificationSucceeded = await result.current.verifyOtp('001234');
        });

        expect(verificationSucceeded).toBe(true);
        expect(verifyOtp).toHaveBeenCalledWith({ challengeId: 'challenge-1', code: '001234' });
        expect(result.current.stage).toBe('authenticated');
        expect(result.current.accessToken).toBe('session-token');
        expect(result.current.resendInSeconds).toBe(0);
    });

    it('rejects verification when no challenge has been requested', async () => {
        const verifyOtp = vi.spyOn(identityApi, 'verifyOtp');
        const { result } = renderHook(() => useAuthFlow());

        let verificationSucceeded = true;
        await act(async () => {
            verificationSucceeded = await result.current.verifyOtp('001234');
        });

        expect(verificationSucceeded).toBe(false);
        expect(result.current.errorMessage).toBe('Inicia sesión de nuevo para solicitar otro código.');
        expect(verifyOtp).not.toHaveBeenCalled();
    });

    it('stays on the OTP step and shows an error when verification fails', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        vi.spyOn(identityApi, 'verifyOtp').mockRejectedValue(new IdentityApiError(401, 'Usuario no autorizado'));
        const { result } = renderHook(() => useAuthFlow());

        await act(async () => {
            await result.current.login('person@example.com', 'password');
        });
        let verificationSucceeded = true;
        await act(async () => {
            verificationSucceeded = await result.current.verifyOtp('999999');
        });

        expect(verificationSucceeded).toBe(false);
        expect(result.current.stage).toBe('otp');
        expect(result.current.accessToken).toBeNull();
        expect(result.current.errorMessage).toBe('Usuario no autorizado');
    });

    it('replaces the challenge when OTP resend succeeds', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        const resendOtp = vi.spyOn(identityApi, 'resendOtp').mockResolvedValue({ challengeId: 'challenge-2' });
        const verifyOtp = vi.spyOn(identityApi, 'verifyOtp').mockResolvedValue({ accessToken: 'session-token' });
        const { result } = renderHook(() => useAuthFlow());

        await act(async () => {
            await result.current.login('person@example.com', 'password');
        });
        await act(async () => {
            await result.current.resendOtp();
        });
        await act(async () => {
            await result.current.verifyOtp('001234');
        });

        expect(resendOtp).toHaveBeenCalledWith({ challengeId: 'challenge-1' });
        expect(verifyOtp).toHaveBeenCalledWith({ challengeId: 'challenge-2', code: '001234' });
        expect(result.current.stage).toBe('authenticated');
    });

    it('preserves the OTP challenge and countdown when resend fails', async () => {
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        const resendOtp = vi.spyOn(identityApi, 'resendOtp')
            .mockRejectedValue(new IdentityApiError(503, 'No se pudo enviar un nuevo código. Inténtalo más tarde.'));
        const { result } = renderHook(() => useAuthFlow());

        await act(async () => {
            await result.current.login('person@example.com', 'password');
        });
        let resendSucceeded = true;
        await act(async () => {
            resendSucceeded = await result.current.resendOtp();
        });

        expect(resendSucceeded).toBe(false);
        expect(resendOtp).toHaveBeenCalledWith({ challengeId: 'challenge-1' });
        expect(result.current.stage).toBe('otp');
        expect(result.current.resendInSeconds).toBe(60);
        expect(result.current.errorMessage).toBe('No se pudo enviar un nuevo código. Inténtalo más tarde.');
    });

    it('decrements the resend countdown and clears session state on reset', async () => {
        vi.useFakeTimers();
        vi.spyOn(identityApi, 'login').mockResolvedValue({ challengeId: 'challenge-1' });
        vi.spyOn(identityApi, 'verifyOtp').mockResolvedValue({ accessToken: 'session-token' });
        const { result } = renderHook(() => useAuthFlow());

        await act(async () => {
            await result.current.login('person@example.com', 'password');
        });
        await act(async () => {
            await vi.advanceTimersByTimeAsync(1000);
        });
        expect(result.current.resendInSeconds).toBe(59);

        await act(async () => {
            await result.current.verifyOtp('001234');
            result.current.reset();
        });

        expect(result.current.stage).toBe('credentials');
        expect(result.current.accessToken).toBeNull();
        expect(result.current.errorMessage).toBeNull();
        expect(result.current.resendInSeconds).toBe(0);
    });
});