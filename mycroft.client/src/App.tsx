import { AuthPage } from './features/auth/components/AuthPage';
import { RegistrationPage } from './features/auth/components/RegistrationPage';
import { PublicHomePage } from './features/publicHome/components/PublicHomePage';
import { SessionDashboardPlaceholder } from './features/auth/components/SessionDashboardPlaceholder';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { useAuthSession } from './shared/auth/AuthSessionProvider';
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
                <Route path="/dashboard" element={<SessionDashboardPlaceholder />} />
                <Route path="*" element={<Navigate to={isAuthenticated ? '/dashboard' : '/'} replace />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;