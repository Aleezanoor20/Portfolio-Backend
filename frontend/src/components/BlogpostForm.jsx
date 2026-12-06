import { useState } from 'react'

export default function BlogpostForm({ blogpost, onSave, onCancel, busy }) {
  const [titel, setTitel] = useState(blogpost?.titel ?? '')
  const [inhoud, setInhoud] = useState(blogpost?.inhoud ?? '')
  const [error, setError] = useState('')

  async function submit(e) {
    e.preventDefault()
    setError('')

    if (titel.trim().length < 2) {
      setError('Titel moet minimaal 2 tekens bevatten.')
      return
    }

    if (!inhoud.trim()) {
      setError('Inhoud is verplicht.')
      return
    }

    await onSave({
      titel: titel.trim(),
      inhoud: inhoud.trim()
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
        Inhoud
        <textarea
          value={inhoud}
          onChange={(e) => setInhoud(e.target.value)}
          required
        />
      </label>

      {error && <p>{error}</p>}

      <button type="submit" disabled={busy}>
        {blogpost ? 'Wijzigingen opslaan' : 'Blogpost toevoegen'}
      </button>

      <button type="button" onClick={onCancel} disabled={busy}>
        Annuleren
      </button>
    </form>
  )
}