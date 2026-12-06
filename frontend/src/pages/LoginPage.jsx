import { useState } from 'react'
import * as authApi from '../api/auth.js'
import { useAuth } from '../auth/AuthContext.jsx'

export default function LoginPage() {
  const { refreshUser } = useAuth()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [message, setMessage] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()
    setMessage('')

    try {
      await authApi.login({
        email,
        password,
      })

      await refreshUser()
      setMessage('Inloggen gelukt.')
    } catch (error) {
      setMessage(error.message)
    }
  }

  return (
    <main>
      <h2>Inloggen</h2>

      <form onSubmit={handleSubmit}>
        <label>
          E-mail
          <input
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </label>

        <label>
          Wachtwoord
          <input
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
          />
        </label>

        <button type="submit">Inloggen</button>
      </form>

      {message && <p>{message}</p>}
    </main>
  )
}