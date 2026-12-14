import { useEffect, useState } from 'react'

const iso = (d) => d.toLocaleDateString('en-CA')   // local date as YYYY-MM-DD
const lastDays = (n) =>
  Array.from({ length: n }, (_, i) => {
    const d = new Date()
    d.setDate(d.getDate() - (n - 1 - i))
    return d
  })

function HabitCard({ habit, detail, onCheckIn, onRemove }) {
  const days = lastDays(7)
  const todayIso = iso(days[6])
  const done = detail?.dates.has(todayIso)
  const streak = detail?.streak ?? 0

  return (
    <article className="habit">
      <div className="habit-top">
        <h3>{habit.name}</h3>
        <span className={`streak ${streak > 0 ? 'hot' : ''}`}>🔥 {streak}</span>
      </div>

      <div className="week">
        {days.map(d => {
          const key = iso(d)
          const checked = detail?.dates.has(key)
          return (
            <button key={key} disabled={checked}
                    className={`day ${checked ? 'on' : ''} ${key === todayIso ? 'today' : ''}`}
                    title={checked ? 'Done' : 'Mark as done'}
                    onClick={() => onCheckIn(habit, key, key === todayIso)}>
              <small>{d.toLocaleDateString('en-IN', { weekday: 'short' }).slice(0, 2)}</small>
              <span>{checked ? '✓' : d.getDate()}</span>
            </button>
          )
        })}
      </div>

      <div className="habit-actions">
        <button className="primary" disabled={done} onClick={() => onCheckIn(habit, todayIso, true)}>
          {done ? 'Done for today ✓' : 'Check in today'}
        </button>
        <button className="ghost" onClick={() => onRemove(habit)}>Remove</button>
      </div>
    </article>
  )
}

export default function App() {
  const [token, setToken] = useState(() => localStorage.getItem('token') ?? '')
  const [habits, setHabits] = useState([])
  const [details, setDetails] = useState({})
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [mode, setMode] = useState('login')
  const [message, setMessage] = useState('')

  async function api(path, { method = 'GET', body } = {}) {
    const res = await fetch(`/api${path}`, {
      method,
      headers: {
        'Content-Type': 'application/json',
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
      },
      body: body ? JSON.stringify(body) : undefined,
    })
    if (res.status === 401 && token) logout()
    const isJson = res.headers.get('content-type')?.includes('json')
    return { ok: res.ok, status: res.status, data: isJson ? await res.json() : null }
  }

  function logout() {
    localStorage.removeItem('token')
    setToken('')
    setHabits([])
  }

  async function loadAll() {
    const list = await api('/habits')
    if (!list.ok) return
    const entries = await Promise.all(list.data.map(async (h) => {
      const [c, s] = await Promise.all([api(`/habits/${h.id}/checkins`), api(`/habits/${h.id}/streak`)])
      return [h.id, {
        dates: new Set((c.data ?? []).map(x => x.date)),
        streak: s.data?.currentStreak ?? 0,
      }]
    }))
    setHabits(list.data)
    setDetails(Object.fromEntries(entries))
  }

  useEffect(() => { if (token) loadAll() }, [token])

  async function authenticate(e) {
    e.preventDefault()
    setMessage('')
    const res = await fetch(`/api/auth/${mode}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password }),
    })
    if (!res.ok) {
      setMessage(mode === 'login'
        ? 'Wrong email or password.'
        : 'Could not register: the email is taken or the password is under 8 characters.')
      return
    }
    const data = await res.json()
    localStorage.setItem('token', data.token)
    setToken(data.token)
    setPassword('')
  }

  async function addHabit(e) {
    e.preventDefault()
    setMessage('')
    const { ok } = await api('/habits', { method: 'POST', body: { name } })
    if (!ok) return setMessage('Give your habit a name (up to 60 characters).')
    setName('')
    loadAll()
  }

  async function checkIn(habit, date, isToday) {
    setMessage('')
    const { ok, status } = await api(`/habits/${habit.id}/checkins`, {
      method: 'POST',
      body: isToday ? {} : { date },   // for today, let the server decide the date
    })
    if (status === 409) setMessage('Already checked in for that day.')
    else if (!ok) setMessage('Could not save that check-in.')
    loadAll()
  }

  async function removeHabit(habit) {
    if (!window.confirm(`Remove "${habit.name}" and its history?`)) return
    await api(`/habits/${habit.id}`, { method: 'DELETE' })
    loadAll()
  }

  if (!token) {
    return (
      <main className="shell auth">
        <h1>Habit Tracker</h1>
        <p className="muted">Small steps, every day. Build a streak.</p>
        <form onSubmit={authenticate}>
          <input type="email" placeholder="Email" value={email} onChange={e => setEmail(e.target.value)} required />
          <input type="password" placeholder="Password (min 8)" value={password} onChange={e => setPassword(e.target.value)} required />
          <button className="primary">{mode === 'login' ? 'Log in' : 'Create account'}</button>
        </form>
        {message && <p className="toast">{message}</p>}
        <button className="ghost" onClick={() => setMode(mode === 'login' ? 'register' : 'login')}>
          {mode === 'login' ? 'New here? Register' : 'Have an account? Log in'}
        </button>
      </main>
    )
  }

  const todayIso = iso(new Date())
  const doneToday = habits.filter(h => details[h.id]?.dates.has(todayIso)).length
  const bestStreak = Math.max(0, ...habits.map(h => details[h.id]?.streak ?? 0))
  const hour = new Date().getHours()
  const greeting = hour < 12 ? 'Good morning' : hour < 17 ? 'Good afternoon' : 'Good evening'

  return (
    <main className="shell">
      <header className="top">
        <div>
          <h1>Habit Tracker</h1>
          <p className="muted">
            {greeting} · {new Date().toLocaleDateString('en-IN', { weekday: 'long', day: 'numeric', month: 'long' })}
          </p>
        </div>
        <button className="ghost" onClick={logout}>Log out</button>
      </header>

      <section className="stats">
        <div className="stat"><b>{habits.length}</b><span>Habits</span></div>
        <div className="stat"><b>{doneToday}/{habits.length}</b><span>Done today</span></div>
        <div className="stat"><b>{bestStreak}</b><span>Best streak</span></div>
      </section>

      <form className="add" onSubmit={addHabit}>
        <input value={name} onChange={e => setName(e.target.value)} placeholder="New habit, e.g. Read 20 minutes" />
        <button className="primary">Add</button>
      </form>

      {message && <p className="toast" role="status">{message}</p>}

      {habits.length === 0 ? (
        <div className="empty">
          <p>🌱 No habits yet.</p>
          <p>Add your first one above and check in today.</p>
        </div>
      ) : (
        <section className="habits">
          {habits.map(h => (
            <HabitCard key={h.id} habit={h} detail={details[h.id]} onCheckIn={checkIn} onRemove={removeHabit} />
          ))}
        </section>
      )}
    </main>
  )
}