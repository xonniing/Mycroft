import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { userDirectoryApi } from './userDirectoryApi';

const fetchMock = vi.fn<typeof fetch>();

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

describe('userDirectoryApi', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
        vi.useRealTimers();
    });

    it('sends an authenticated paged search with only the approved query values', async () => {
        const body = {
            items: [{ id: 'user-id', fullName: 'Ada Lovelace' }],
            page: 2,
            pageSize: 20,
            totalCount: 21,
        };
        fetchMock.mockResolvedValue(createResponse(200, body));

        await expect(userDirectoryApi.search('session-token', 'Ada Lovelace & Co', 2))
            .resolves.toEqual(body);

        const [url, init] = fetchMock.mock.calls[0]!;
        expect(url).toBe('/api/v1/users/directory?search=Ada+Lovelace+%26+Co&page=2');
        expect(init?.headers).toEqual({ Authorization: 'Bearer session-token' });
        expect(String(url)).not.toContain('OrganizationId');
        expect(String(url)).not.toContain('pageSize');
    });

    it('uses the dedicated ID route without a search query', async () => {
        const person = { id: 'person-guid', fullName: 'Ada Lovelace' };
        fetchMock.mockResolvedValue(createResponse(200, person));

        await expect(userDirectoryApi.getById('session-token', person.id)).resolves.toEqual(person);

        expect(fetchMock).toHaveBeenCalledWith('/api/v1/users/directory/person-guid', {
            headers: { Authorization: 'Bearer session-token' },
            signal: expect.any(AbortSignal),
        });
    });

    it('propagates cancellation to an in-flight request', async () => {
        const controller = new AbortController();
        fetchMock.mockImplementation((_input, init) => new Promise((_resolve, reject) => {
            init?.signal?.addEventListener('abort', () => reject(new DOMException('Aborted', 'AbortError')));
        }));

        const search = userDirectoryApi.search('session-token', 'Ada', 1, controller.signal);
        controller.abort();

        await expect(search).rejects.toMatchObject({ statusCode: 0 });
        expect(fetchMock.mock.calls[0]?.[1]?.signal?.aborted).toBe(true);
    });
});