
import { Link } from 'react-router-dom'
import { useAuth } from './auth/AuthContext.jsx'
import RegisterPage from './pages/RegisterPage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import BlogpostsPage from './pages/BlogpostsPage.jsx'
import BlogpostPage from './pages/BlogpostPage.jsx'
import ProjectPage from './pages/ProjectPage.jsx'
import { Routes, Route, Navigate } from 'react-router-dom'
import ProjectsPage from './pages/ProjectsPage.jsx'

export default function App() {
  const { user, logout } = useAuth()
  return (
    <>
      <header>
  <h1>Aleeza Noor</h1>

  <nav>
    <Link to="/projects">Projecten</Link>
    {' | '}
    <Link to="/blogposts">Blogposts</Link>
    {' | '}

    {user ? (
      <>
        <span>{user.email}</span>
        {' | '}
        <button onClick={logout}>Uitloggen</button>
      </>
    ) : (
      <>
        <Link to="/login">Inloggen</Link>
        {' | '}
        <Link to="/register">Registreren</Link>
      </>
    )}
  </nav>
</header>

      <Routes>
  <Route path="/projects" element={<ProjectsPage />} />
  <Route path="/projects/:id" element={<ProjectPage />} />
  <Route path="/blogposts" element={<BlogpostsPage />} />
  <Route path="/blogposts/:id" element={<BlogpostPage />} />
  <Route path="/login" element={<LoginPage />} />
  <Route path="/register" element={<RegisterPage />}
  />
  <Route path="*" element={<p>Pagina niet gevonden.</p>} />
  <Route path="/" element={<Navigate to="/projects" replace />} />
</Routes>

      <footer>WPFW – Opdracht 6 – Aleeza Noor</footer>
    </>
  )
} 