import { useEffect, useState } from 'react'

export default function App() {
  const [token, setToken] = useState(() => localStorage.getItem('token') ?? '')
  const [habits, setHabits] = useState([])
  const [streaks, setStreaks] = useState({})
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')

  const api = (path, options = {}) =>
    fetch(`/api${path}`, {
      ...options,
      headers: {
        'Content-Type': 'application/json',
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
      },
    })

  function logout() {
    localStorage.removeItem('token')
    setToken('')
    setHabits([])
  }

  async function load() {
    const res = await api('/habits')
    if (res.status === 401) return logout()
    const list = await res.json()
    setHabits(list)
    const entries = await Promise.all(
      list.map(async h => {
        const s = await (await api(`/habits/${h.id}/streak`)).json()
        return [h.id, s.currentStreak]
      })
    )
    setStreaks(Object.fromEntries(entries))
  }

  useEffect(() => { if (token) load() }, [token])

  async function authenticate(mode) {
    setError('')
    const res = await fetch(`/api/auth/${mode}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password }),
    })
    if (!res.ok)
      return setError(mode === 'login'
        ? 'Wrong email or password.'
        : 'Could not register (email taken, or password under 8 characters).')
    const data = await res.json()
    localStorage.setItem('token', data.token)
    setToken(data.token)
    setPassword('')
  }

  async function addHabit(e) {
    e.preventDefault()
    setError('')
    const res = await api('/habits', { method: 'POST', body: JSON.stringify({ name }) })
    if (!res.ok) return setError('Name is required (max 60 characters).')
    setName('')
    load()
  }

  async function checkIn(id) {
    setError('')
    const res = await api(`/habits/${id}/checkins`, { method: 'POST', body: '{}' })
    if (res.status === 409) setError('Already checked in today.')
    load()
  }

  const page = { maxWidth: 480, margin: '2rem auto', fontFamily: 'sans-serif' }

  if (!token) {
    return (
      <main style={page}>
        <h1>Habit Tracker</h1>
        <input placeholder="Email" value={email} onChange={e => setEmail(e.target.value)} />{' '}
        <input type="password" placeholder="Password (min 8)" value={password}
               onChange={e => setPassword(e.target.value)} />{' '}
        <button onClick={() => authenticate('login')}>Log in</button>{' '}
        <button onClick={() => authenticate('register')}>Register</button>
        {error && <p style={{ color: 'crimson' }}>{error}</p>}
      </main>
    )
  }

  return (
    <main style={page}>
      <h1>Habit Tracker</h1>
      <button onClick={logout}>Log out</button>
      <form onSubmit={addHabit}>
        <input value={name} onChange={e => setName(e.target.value)} placeholder="New habit" />
        <button>Add</button>
      </form>
      {error && <p style={{ color: 'crimson' }}>{error}</p>}
      <ul>
        {habits.map(h => (
          <li key={h.id}>
            {h.name}: {streaks[h.id] ?? 0} day streak{' '}
            <button onClick={() => checkIn(h.id)}>Check in</button>
          </li>
        ))}
      </ul>
    </main>
  )
}