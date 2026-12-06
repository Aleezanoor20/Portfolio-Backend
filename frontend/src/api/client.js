export async function apiRequest(path, options = {}) {
  const { body, ...rest } = options

  const request = {
    ...rest,
    credentials: 'include',
    headers: {
      ...(body !== undefined
        ? { 'Content-Type': 'application/json' }
        : {}),
      ...options.headers,
    },
    ...(body !== undefined
      ? { body: JSON.stringify(body) }
      : {}),
  }

  const result = await fetch(`/api${path}`, request)

  if (!result.ok) {
  if (result.status === 401) {
    throw new Error('Niet ingelogd.')
  }

  if (result.status === 403) {
    throw new Error('Onvoldoende rechten.')
  }

  if (result.status === 404) {
    return null
  }

  throw new Error('Er is iets misgegaan.')
}

  if (result.status === 204) {
  return null
}

const text = await result.text()

try {
  return JSON.parse(text)
} catch {
  return text
}
}