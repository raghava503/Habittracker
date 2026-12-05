import { useEffect, useState } from 'react'

const api = (path, options) =>
  fetch(`/api${path}`, { headers: { 'Content-Type': 'application/json' }, ...options })

export default function App() {
  const [habits, setHabits] = useState([])
  const [streaks, setStreaks] = useState({})
  const [name, setName] = useState('')
  const [error, setError] = useState('')

  async function load() {
    const list = await (await api('/habits')).json()
    setHabits(list)
    const entries = await Promise.all(
      list.map(async h => {
        const s = await (await api(`/habits/${h.id}/streak`)).json()
        return [h.id, s.currentStreak]
      })
    )
    setStreaks(Object.fromEntries(entries))
  }

  useEffect(() => { load() }, [])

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

  return (
    <main style={{ maxWidth: 480, margin: '2rem auto', fontFamily: 'sans-serif' }}>
      <h1>Habit Tracker</h1>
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