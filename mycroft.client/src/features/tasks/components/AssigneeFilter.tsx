import { useEffect, useState } from 'react';
import { useUserDirectory, useUserDirectoryPerson } from '../hooks/useUserDirectory';
import { UserDirectoryApiError } from '../services/userDirectoryApi';
import './AssigneeFilter.css';

const SEARCH_DEBOUNCE_MS = 300;

interface AssigneeFilterProps {
    selectedId: string | null;
    onSelectionChange: (userId: string | null) => void;
}

/** Lets the user choose one assignee from the authenticated organization's directory. */
export function AssigneeFilter({ selectedId, onSelectionChange }: AssigneeFilterProps) {
    const [search, setSearch] = useState('');
    const [debouncedSearch, setDebouncedSearch] = useState('');
    const [page, setPage] = useState(1);
    const [activeIndex, setActiveIndex] = useState(-1);
    const directoryQuery = useUserDirectory(debouncedSearch, page);
    const selectedPersonQuery = useUserDirectoryPerson(selectedId);
    const items = directoryQuery.data?.items ?? [];
    const pageSize = directoryQuery.data?.pageSize ?? 20;
    const totalPages = Math.max(Math.ceil((directoryQuery.data?.totalCount ?? 0) / pageSize), 1);
    const isUnavailable = selectedPersonQuery.isError
        && selectedPersonQuery.error instanceof UserDirectoryApiError
        && selectedPersonQuery.error.statusCode === 404;

    useEffect(() => {
        const timeoutId = window.setTimeout(() => setDebouncedSearch(search.trim()), SEARCH_DEBOUNCE_MS);
        return () => window.clearTimeout(timeoutId);
    }, [search]);

    function updateSearch(value: string): void {
        setSearch(value);
        if (value.trim().length === 0) {
            setDebouncedSearch('');
        }
        setPage(1);
        setActiveIndex(-1);
    }

    function choosePerson(userId: string): void {
        onSelectionChange(userId);
        setActiveIndex(-1);
    }

    function handleSearchKeyDown(event: React.KeyboardEvent<HTMLInputElement>): void {
        if (event.key === 'Escape') {
            setActiveIndex(-1);
            return;
        }

        if (items.length === 0 || !['ArrowDown', 'ArrowUp', 'Enter'].includes(event.key)) {
            return;
        }

        event.preventDefault();
        if (event.key === 'Enter' && activeIndex >= 0) {
            choosePerson(items[activeIndex].id);
            return;
        }

        setActiveIndex(current => {
            if (event.key === 'ArrowDown') return (current + 1) % items.length;
            return (current - 1 + items.length) % items.length;
        });
    }

    const showResults = search.trim().length > 0 && search.trim() === debouncedSearch;

    return (
        <div className="assignee-filter">
            <label className="assignee-filter__label" htmlFor="assignee-search">
                Persona asignada
            </label>
            {selectedId !== null && (
                <div className="assignee-filter__selection">
                    <span>
                        {selectedPersonQuery.isPending
                            ? 'Cargando persona...'
                            : isUnavailable
                                ? 'Persona no disponible'
                                : selectedPersonQuery.isError
                                    ? 'No se pudo resolver la persona'
                                    : selectedPersonQuery.data?.fullName ?? 'Persona no disponible'}
                    </span>
                    {selectedPersonQuery.isError && !isUnavailable && (
                        <button
                            className="assignee-filter__text-button"
                            type="button"
                            onClick={() => void selectedPersonQuery.refetch()}
                        >
                            Reintentar
                        </button>
                    )}
                    <button
                        className="assignee-filter__clear"
                        type="button"
                        aria-label="Limpiar persona asignada"
                        onClick={() => onSelectionChange(null)}
                    >
                        Quitar
                    </button>
                </div>
            )}
            <input
                id="assignee-search"
                className="assignee-filter__input"
                type="search"
                role="combobox"
                aria-autocomplete="list"
                aria-expanded={showResults}
                aria-controls="assignee-results"
                aria-activedescendant={activeIndex >= 0 ? `assignee-option-${activeIndex}` : undefined}
                value={search}
                onChange={event => updateSearch(event.target.value)}
                onKeyDown={handleSearchKeyDown}
                placeholder="Buscar por nombre"
            />
            {showResults && (
                <>
                    {directoryQuery.isPending || directoryQuery.isFetching ? (
                        <div className="assignee-filter__message" role="status">Buscando personas...</div>
                    ) : directoryQuery.isError ? (
                        <div className="assignee-filter__message assignee-filter__message--error" role="alert">
                            No se pudieron obtener resultados.
                            <button
                                className="assignee-filter__text-button"
                                type="button"
                                onClick={() => void directoryQuery.refetch()}
                            >
                                Reintentar
                            </button>
                        </div>
                    ) : items.length === 0 ? (
                        <div className="assignee-filter__message" role="status">No se encontraron personas.</div>
                    ) : (
                        <div className="assignee-filter__results" id="assignee-results" role="listbox" aria-label="Personas">
                            {items.map((person, index) => (
                                <div
                                    className={`assignee-filter__option${index === activeIndex ? ' is-active' : ''}`}
                                    id={`assignee-option-${index}`}
                                    key={person.id}
                                    role="option"
                                    aria-selected={person.id === selectedId}
                                    onClick={() => choosePerson(person.id)}
                                >
                                    {person.fullName}
                                </div>
                            ))}
                        </div>
                    )}
                    {directoryQuery.data !== undefined && directoryQuery.data.totalCount > 0 && (
                        <nav className="assignee-filter__pagination" aria-label="Páginas de personas">
                            <button
                                type="button"
                                aria-label="Página anterior de personas"
                                disabled={page <= 1 || directoryQuery.isFetching}
                                onClick={() => setPage(current => Math.max(current - 1, 1))}
                            >
                                Anterior
                            </button>
                            <span>Página {page} de {totalPages}</span>
                            <button
                                type="button"
                                aria-label="Página siguiente de personas"
                                disabled={page >= totalPages || directoryQuery.isFetching}
                                onClick={() => setPage(current => Math.min(current + 1, totalPages))}
                            >
                                Siguiente
                            </button>
                        </nav>
                    )}
                </>
            )}
        </div>
    );
}