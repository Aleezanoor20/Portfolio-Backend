import { useEffect, useState } from 'react'
import {
  getBlogposts,
  createBlogpost,
  updateBlogpost,
  deleteBlogpost
} from '../api/blogposts.js'
import BlogpostCard from '../components/BlogpostCard.jsx'
import BlogpostForm from '../components/BlogpostForm.jsx'
import { useAuth } from '../auth/AuthContext.jsx'

export default function BlogpostsPage() {
  const { canEdit } = useAuth()

  const [blogposts, setBlogposts] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [editing, setEditing] = useState(undefined)
  const [busy, setBusy] = useState(false)

  async function loadBlogposts() {
    try {
      const data = await getBlogposts()
      setBlogposts(data)
      setStatus(data.length ? 'success' : 'empty')
    } catch (error) {
      console.error(error)
      setStatus('error')
    }
  }

  useEffect(() => {
    loadBlogposts()
  }, [])

  async function saveBlogpost(blogpost) {
    setBusy(true)
    setError('')
    setMessage('')

    try {
      if (editing) {
        await updateBlogpost(editing.id, blogpost)
      } else {
        await createBlogpost(blogpost)
      }

      setEditing(undefined)
      await loadBlogposts()
      setMessage('Blogpost opgeslagen.')
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  async function removeBlogpost(blogpost) {
    if (!window.confirm(`Blogpost '${blogpost.titel}' verwijderen?`)) {
      return
    }

    setBusy(true)
    setError('')
    setMessage('')

    try {
      await deleteBlogpost(blogpost.id)
      await loadBlogposts()
      setMessage('Blogpost verwijderd.')
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  if (status === 'loading') {
    return <p>Blogposts laden...</p>
  }

  if (status === 'error') {
    return <p>Blogposts konden niet worden geladen.</p>
  }

  return (
    <main>
      <h2>Blogposts</h2>

      {canEdit && (
        <button
          onClick={() => setEditing(null)}
          disabled={busy}
        >
          Nieuwe blogpost
        </button>
      )}

      {canEdit && editing !== undefined && (
        <BlogpostForm
          blogpost={editing}
          onSave={saveBlogpost}
          onCancel={() => setEditing(undefined)}
          busy={busy}
        />
      )}

      {message && <p>{message}</p>}
      {error && <p>{error}</p>}

      {status === 'empty' ? (
        <p>Er zijn nog geen blogposts.</p>
      ) : (
        blogposts.map((blogpost) => (
          <div key={blogpost.id}>
            <BlogpostCard blogpost={blogpost} />

            {canEdit && (
              <>
                <button
                  onClick={() => setEditing(blogpost)}
                  disabled={busy}
                >
                  Wijzigen
                </button>

                <button
                  onClick={() => removeBlogpost(blogpost)}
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