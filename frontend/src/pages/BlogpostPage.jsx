import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { getBlogpost } from '../api/blogposts.js'

export default function BlogpostPage() {
  const { id } = useParams()
  const [blogpost, setBlogpost] = useState(null)
  const [status, setStatus] = useState('loading')

  useEffect(() => {
    const controller = new AbortController()

    setStatus('loading')

    getBlogpost(id, controller.signal)
      .then((data) => {
        if (controller.signal.aborted) return

        if (data === null) {
          setStatus('not-found')
          return
        }

        setBlogpost(data)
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
    return <p>Blogpost laden...</p>
  }

  if (status === 'error') {
    return <p>Blogpost kon niet worden geladen.</p>
  }

  if (status === 'not-found') {
    return <p>Blogpost niet gevonden.</p>
  }

  return (
    <main>
      <h2>{blogpost.titel}</h2>
      <p>{blogpost.inhoud}</p>
    </main>
  )
}