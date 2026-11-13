import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthSessionContext } from '../../../shared/auth/AuthSessionContext';
import { AssigneeFilter } from './AssigneeFilter';

const fetchMock = vi.fn<typeof fetch>();
const firstPerson = { id: 'user-1', fullName: 'Ada Lovelace' };

function createResponse(status: number, body: unknown): Response {
    return {
        ok: status >= 200 && status < 300,
        status,
        json: vi.fn().mockResolvedValue(body),
    } as unknown as Response;
}

function renderFilter(selectedId: string | null = null, onSelectionChange = vi.fn()) {
    const queryClient = new QueryClient({
        defaultOptions: { queries: { retry: false, gcTime: 0 } },
    });
    return {
        onSelectionChange,
        ...render(
            <QueryClientProvider client={queryClient}>
                <AuthSessionContext.Provider value={{
                    accessToken: 'session-token',
                    isAuthenticated: true,
                    role: null,
                    setAccessToken: vi.fn(),
                    logout: vi.fn(),
                }}>
                    <AssigneeFilter selectedId={selectedId} onSelectionChange={onSelectionChange} />
                </AuthSessionContext.Provider>
            </QueryClientProvider>,
        ),
    };
}

describe('AssigneeFilter', () => {
    beforeEach(() => {
        fetchMock.mockReset();
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        vi.unstubAllGlobals();
    });

    it('does not search until a non-empty term has passed the debounce', async () => {
        const user = userEvent.setup();
        renderFilter();
        const input = screen.getByRole('combobox', { name: 'Persona asignada' });

        await user.type(input, '   ');
        await new Promise(resolve => setTimeout(resolve, 350));
        expect(fetchMock).not.toHaveBeenCalled();

        await user.clear(input);
        await user.type(input, 'Ada');
        await new Promise(resolve => setTimeout(resolve, 250));
        expect(fetchMock).not.toHaveBeenCalled();
        await waitFor(() => expect(fetchMock).toHaveBeenCalledTimes(1));
        expect(fetchMock.mock.calls[0]?.[0]).toContain('search=Ada');

        await user.clear(input);
        expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
        expect(fetchMock).toHaveBeenCalledTimes(1);
    });

    it('keeps the search and selected person while paging through results', async () => {
        fetchMock.mockImplementation(async input => {
            const page = new URL(String(input), 'http://localhost').searchParams.get('page');
            return createResponse(200, {
                items: [page === '1' ? firstPerson : { id: 'user-2', fullName: 'Grace Hopper' }],
                page: Number(page),
                pageSize: 20,
                totalCount: 21,
            });
        });
        const user = userEvent.setup();
        const { onSelectionChange } = renderFilter();
        const input = screen.getByRole('combobox', { name: 'Persona asignada' });
        await user.type(input, 'Ada');
        await new Promise(resolve => setTimeout(resolve, 350));

        await user.click(await screen.findByRole('option', { name: 'Ada Lovelace' }));
        expect(onSelectionChange).toHaveBeenCalledWith(firstPerson.id);
        fireEvent.click(screen.getByRole('button', { name: 'Página siguiente de personas' }));

        expect(input).toHaveValue('Ada');
        await screen.findByRole('option', { name: 'Grace Hopper' });
        expect(screen.getByRole('button', { name: 'Página siguiente de personas' })).toBeDisabled();
    });

    it('shows no-results and retries a failed directory search without selecting anyone', async () => {
        fetchMock.mockResolvedValueOnce(createResponse(503, {}));
        fetchMock.mockResolvedValueOnce(createResponse(200, {
            items: [], page: 1, pageSize: 20, totalCount: 0,
        }));
        const user = userEvent.setup();
        const { onSelectionChange } = renderFilter();
        await user.type(screen.getByRole('combobox', { name: 'Persona asignada' }), 'Nobody');
        await new Promise(resolve => setTimeout(resolve, 350));
        await user.click(await screen.findByRole('button', { name: 'Reintentar' }));

        expect(await screen.findByRole('status')).toHaveTextContent('No se encontraron personas.');
        expect(onSelectionChange).not.toHaveBeenCalled();
        expect(fetchMock).toHaveBeenCalledTimes(2);
    });

    it('shows the exact unavailable label for a restored ID and allows clearing it', async () => {
        fetchMock.mockResolvedValue(createResponse(404, {}));
        const { onSelectionChange } = renderFilter('missing-user');

        expect(await screen.findByText('Persona no disponible')).toBeInTheDocument();
        await userEvent.click(screen.getByRole('button', { name: 'Limpiar persona asignada' }));

        expect(onSelectionChange).toHaveBeenCalledWith(null);
        expect(fetchMock).toHaveBeenCalledWith('/api/v1/users/directory/missing-user', expect.any(Object));
    });

    it('supports Arrow navigation and Enter selection', async () => {
        fetchMock.mockResolvedValue(createResponse(200, {
            items: [firstPerson], page: 1, pageSize: 20, totalCount: 1,
        }));
        const user = userEvent.setup();
        const { onSelectionChange } = renderFilter();
        const input = screen.getByRole('combobox', { name: 'Persona asignada' });
        await user.type(input, 'Ada');
        await screen.findByRole('option', { name: 'Ada Lovelace' });

        await user.keyboard('{ArrowDown}{Enter}');

        expect(onSelectionChange).toHaveBeenCalledWith(firstPerson.id);
    });
});