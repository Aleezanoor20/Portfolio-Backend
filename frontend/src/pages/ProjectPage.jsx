import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { getProject } from '../api/projects.js'

export default function ProjectPage() {
  const { id } = useParams()
  const [project, setProject] = useState(null)
  const [status, setStatus] = useState('loading')

  useEffect(() => {
    const controller = new AbortController()

    setStatus('loading')

    getProject(id, controller.signal)
      .then((data) => {
  if (controller.signal.aborted) return

  if (data === null) {
    setStatus('not-found')
    return
  }

  setProject(data)
  setStatus('success')
})
      .catch((error) => {
        if (error.name !== 'AbortError') {
          console.error(error)
          setStatus('error')
        }
      })

    return () => controller.abort()
  }, [id])

  if (status === 'loading') {
    return <p>Project laden...</p>
  }

  if (status === 'error') {
    return <p>Project kon niet worden geladen.</p>
  }
  if (status === 'not-found') {
  return <p>Project niet gevonden.</p>
}

  return (
    <main>
      <h2>{project.titel}</h2>
      <p>{project.beschrijving}</p>
      <p>{project.categorie}</p>
      <a href={project.gitHubUrl}>GitHub</a>
    </main>
  )
}