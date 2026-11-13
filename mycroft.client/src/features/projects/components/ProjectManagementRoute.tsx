import { Navigate } from 'react-router-dom';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { ProjectManagementPage } from './ProjectManagementPage';

/** Restricts the management route to organization managers and administrators. */
export function ProjectManagementRoute() {
    const { role } = useAuthSession();

    if (role !== 2 && role !== 3) {
        return <Navigate to="/dashboard" replace />;
    }

    return <ProjectManagementPage />;
}