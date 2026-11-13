import { AuthPage } from './features/auth/components/AuthPage';
import { RegistrationPage } from './features/auth/components/RegistrationPage';
import { PublicHomePage } from './features/publicHome/components/PublicHomePage';
import { CalendarPlaceholderPage } from './features/calendar/components/CalendarPlaceholderPage';
import { DashboardHomePage } from './features/dashboard/components/DashboardHomePage';
import { TimeTrackingPlaceholderPage } from './features/timeTracking/components/TimeTrackingPlaceholderPage';
import { TaskHistoryPage } from './features/tasks/components/TaskHistoryPage';
import { TaskTrashPage } from './features/tasks/components/TaskTrashPage';
import { TasksPage } from './features/tasks/components/TasksPage';
import { ProfilePage } from './features/profile/components/ProfilePage';
import { ProjectManagementRoute } from './features/projects/components/ProjectManagementRoute';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { PrivateAppLayout } from './layouts/PrivateAppLayout';
import { useAuthSession } from './shared/auth/AuthSessionContext';
import './App.css';

function App() {
    const { isAuthenticated } = useAuthSession();

    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={isAuthenticated ? <Navigate to="/dashboard" replace /> : <PublicHomePage />} />
                <Route
                    path="/login"
                    element={isAuthenticated
                        ? <Navigate to="/dashboard" replace />
                        : <AuthPage />}
                />
                <Route
                    path="/register"
                    element={<RegistrationPage />}
                />
                <Route element={<PrivateAppLayout />}>
                    <Route path="/dashboard" element={<DashboardHomePage />} />
                    <Route path="/tasks" element={<TasksPage />} />
                    <Route path="/tasks/trash" element={<TaskTrashPage />} />
                    <Route path="/tasks/:taskId/history" element={<TaskHistoryPage />} />
                    <Route path="/projects" element={<ProjectManagementRoute />} />
                    <Route path="/calendar" element={<CalendarPlaceholderPage />} />
                    <Route path="/time-tracking" element={<TimeTrackingPlaceholderPage />} />
                    <Route path="/profile" element={<ProfilePage />} />
                </Route>
                <Route path="*" element={<Navigate to={isAuthenticated ? '/dashboard' : '/'} replace />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;