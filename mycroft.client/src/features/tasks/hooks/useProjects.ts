import { useProjectList } from '../../projects/hooks/useProjectManagement';

/** Loads the projects available in the authenticated organization. */
export function useProjects() {
    return useProjectList();
}