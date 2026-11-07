import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { profileApi } from './profileApi';

const profileResponse = { fullName: 'Ada Lovelace', email: 'ada@example.com' };
const mockFetch = vi.fn<typeof fetch>();

describe('profileApi', () => {
    beforeEach(() => {
        mockFetch.mockReset();
        vi.stubGlobal('fetch', mockFetch);
    });

    afterEach(() => vi.unstubAllGlobals());

    it('loads the own profile from the authenticated endpoint', async () => {
        mockFetch.mockResolvedValue({
            ok: true,
            status: 200,
            json: async () => profileResponse,
        } as Response);

        await expect(profileApi.getOwnProfile('session-token')).resolves.toEqual(profileResponse);

        expect(mockFetch).toHaveBeenCalledWith('/api/v1/profile', {
            headers: { Authorization: 'Bearer session-token' },
            signal: undefined,
        });
    });

    it('patches only fullName and returns the server profile', async () => {
        mockFetch.mockResolvedValue({
            ok: true,
            status: 200,
            json: async () => ({ ...profileResponse, fullName: 'Grace Hopper' }),
        } as Response);

        await expect(profileApi.updateOwnProfile('session-token', { fullName: 'Grace Hopper' }))
            .resolves.toEqual({ ...profileResponse, fullName: 'Grace Hopper' });

        expect(mockFetch).toHaveBeenCalledWith('/api/v1/profile', {
            method: 'PATCH',
            headers: {
                Authorization: 'Bearer session-token',
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ fullName: 'Grace Hopper' }),
            signal: undefined,
        });
        expect(mockFetch.mock.calls[0][1]?.body).not.toContain('userId');
        expect(mockFetch.mock.calls[0][1]?.body).not.toContain('organizationId');
    });

    it('preserves the HTTP status when the server rejects an update', async () => {
        mockFetch.mockResolvedValue({ ok: false, status: 400 } as Response);

        await expect(profileApi.updateOwnProfile('session-token', { fullName: '' }))
            .rejects.toMatchObject({ statusCode: 400 });
    });
});