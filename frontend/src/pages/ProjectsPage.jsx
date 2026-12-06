import { useEffect, useState } from 'react'
import {
  getProjects,
  createProject,
  updateProject,
  deleteProject
} from '../api/projects.js'
import ProjectCard from '../components/ProjectCard.jsx'
import ProjectForm from '../components/ProjectForm.jsx'
import { useAuth } from '../auth/AuthContext.jsx'

export default function ProjectsPage() {
  const { canEdit } = useAuth()

  const [projects, setProjects] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [editing, setEditing] = useState(undefined)
  const [busy, setBusy] = useState(false)

  async function loadProjects() {
    try {
      const data = await getProjects()
      setProjects(data)
      setStatus(data.length ? 'success' : 'empty')
    } catch (error) {
      console.error(error)
      setStatus('error')
    }
  }

  useEffect(() => {
    loadProjects()
  }, [])

  async function saveProject(project) {
    setBusy(true)
    setError('')
    setMessage('')

    try {
      if (editing) {
        await updateProject(editing.id, project)
      } else {
        await createProject(project)
      }

      setEditing(undefined)
      await loadProjects()
      setMessage('Project opgeslagen.')
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  async function removeProject(project) {
    if (!window.confirm(`Project '${project.titel}' verwijderen?`)) {
      return
    }

    setBusy(true)
    setError('')
    setMessage('')

    try {
      await deleteProject(project.id)
      await loadProjects()
      setMessage('Project verwijderd.')
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  if (status === 'loading') {
    return <p>Projecten laden...</p>
  }

  if (status === 'error') {
    return <p>Projecten konden niet worden geladen.</p>
  }

  return (
    <main>
      <h2>Projecten</h2>

      {canEdit && (
        <button
          onClick={() => setEditing(null)}
          disabled={busy}
        >
          Nieuw project
        </button>
      )}

      {canEdit && editing !== undefined && (
        <ProjectForm
  project={editing}
  onSave={saveProject}
  onCancel={() => setEditing(undefined)}
  busy={busy}
/>
      )}

      {message && <p>{message}</p>}
      {error && <p>{error}</p>}

      {status === 'empty' ? (
        <p>Er zijn nog geen projecten.</p>
      ) : (
        projects.map((project) => (
          <div key={project.id}>
            <ProjectCard project={project} />

            {canEdit && (
              <>
                <button
                  onClick={() => setEditing(project)}
                  disabled={busy}
                >
                  Wijzigen
                </button>

                <button
                  onClick={() => removeProject(project)}
                  disabled={busy}
                >
                  Verwijderen
                </button>
              </>
            )}
          </div>
        ))
      )}
    </main>
  )
}