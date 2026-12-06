import { createContext, useContext, useEffect, useState } from 'react'
import * as authApi from '../api/auth.js'

const AuthContext = createContext(null)

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null)

  async function refreshUser() {
    try {
      const currentUser = await authApi.getMe()
      setUser(currentUser)
    } catch {
      setUser(null)
    }
  }

  useEffect(() => {
    refreshUser()
  }, [])
  async function logout() {
  await authApi.logout()
  setUser(null)
}

  const canEdit =
    user?.roles.some((role) =>
      ['Editor', 'Admin'].includes(role)
    ) ?? false

  return (
    <AuthContext.Provider value={{ user, canEdit, refreshUser, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  return useContext(AuthContext)
}