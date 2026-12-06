import { useState } from 'react'
import * as authApi from '../api/auth.js'

export default function RegisterPage() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [message, setMessage] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()
    setMessage('')

    try {
      await authApi.register({
        email,
        password,
      })

      setMessage('Registratie gelukt. Je kunt nu inloggen.')
    } catch (error) {
      setMessage(error.message)
    }
  }

  return (
    <main>
      <h2>Registreren</h2>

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

        <button type="submit">Registreren</button>
      </form>

      {message && <p>{message}</p>}
    </main>
  )
}