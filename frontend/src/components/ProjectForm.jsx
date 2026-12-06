import { useState } from 'react'

export default function ProjectForm({ project, onSave, onCancel, busy }) {
  const [titel, setTitel] = useState(project?.titel ?? '')
  const [beschrijving, setBeschrijving] = useState(project?.beschrijving ?? '')
  const [categorie, setCategorie] = useState(project?.categorie ?? '')
  const [gitHubUrl, setGitHubUrl] = useState(project?.gitHubUrl ?? '')
  const [error, setError] = useState('')

  async function submit(e) {
    e.preventDefault()
    setError('')

    if (titel.trim().length < 2) {
      setError('Titel moet minimaal 2 tekens bevatten.')
      return
    }

    if (!beschrijving.trim()) {
      setError('Beschrijving is verplicht.')
      return
    }

    if (!categorie.trim()) {
      setError('Categorie is verplicht.')
      return
    }

    if (!gitHubUrl.trim()) {
      setError('GitHub URL is verplicht.')
      return
    }

    await onSave({
      titel: titel.trim(),
      beschrijving: beschrijving.trim(),
      categorie: categorie.trim(),
      gitHubUrl: gitHubUrl.trim()
    })
  }

  return (
    <form onSubmit={submit}>
      <label>
        Titel
        <input
          value={titel}
          onChange={(e) => setTitel(e.target.value)}
          required
        />
      </label>

      <label>
        Beschrijving
        <textarea
          value={beschrijving}
          onChange={(e) => setBeschrijving(e.target.value)}
          required
        />
      </label>

      <label>
        Categorie
        <input
          value={categorie}
          onChange={(e) => setCategorie(e.target.value)}
          required
        />
      </label>

      <label>
        GitHub URL
        <input
          type="url"
          value={gitHubUrl}
          onChange={(e) => setGitHubUrl(e.target.value)}
          required
        />
      </label>

      {error && <p>{error}</p>}

      <button type="submit" disabled={busy}>
        {project ? 'Wijzigingen opslaan' : 'Project toevoegen'}
      </button>

      <button type="button" onClick={onCancel} disabled={busy}>
        Annuleren
      </button>
    </form>
  )
} 