import { AuthPage } from './features/auth/components/AuthPage';
import { PublicHomePage } from './features/publicHome/components/PublicHomePage';
import { BrowserRouter, Link, Navigate, Route, Routes } from 'react-router-dom';
import './App.css';

function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<PublicHomePage />} />
                <Route path="/login" element={<AuthPage />} />
                <Route
                    path="/register"
                    element={(
                        <main className="registration-unavailable" aria-labelledby="registration-unavailable-title">
                            <p className="eyebrow">MYCROFT / REGISTRO</p>
                            <h1 id="registration-unavailable-title">El registro aún no está disponible.</h1>
                            <p>Estamos preparando el acceso a nuevos espacios de trabajo.</p>
                            <Link to="/">Volver al inicio</Link>
                        </main>
                    )}
                />
                <Route path="*" element={<Navigate to="/" replace />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;