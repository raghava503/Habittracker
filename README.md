# Habit Tracker

> **Small steps. Every day.**
> A quiet little corner of the internet for showing up for yourself.

```
       MON   TUE   WED   THU   FRI   SAT   SUN
Read    ✓     ✓     ·     ✓     ✓     ·     ◉
Move    ✓     ·     ✓     ✓     ·     ✓     ◉
        └──────────── one day at a time ────────────┘
```

Habit Tracker helps you turn good intentions into visible momentum. Create an
account, add a habit, check in, and watch your streak grow. No complicated
systems—just a clear view of what you did today and the small wins behind you.

## What you can do

- Create an account and securely sign in.
- Keep a personal list of habits.
- Check in today or fill in a missed day from the past week.
- See the last seven days and your current streak at a glance.
- Remove a habit and its check-in history when it no longer fits.

## Built with

| Frontend | Backend | Data |
| --- | --- | --- |
| React 19 · Vite | ASP.NET Core · .NET 10 | SQLite · Entity Framework Core |
| JavaScript · Oxlint | JWT authentication · Swagger | EF Core migrations |

## Get started

### You’ll need

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/) and npm

### 1. Configure the API

The API uses SQLite and applies database migrations on startup. Set a private,
random JWT signing key (at least 32 bytes) with .NET user-secrets:

```bash
dotnet user-secrets set "Jwt:Key" "<your-random-32-byte-or-longer-key>" --project HabitTracker.Api
```

Start the API on the port expected by the Vite development proxy:

```bash
dotnet run --project HabitTracker.Api --urls http://localhost:5281
```

### 2. Start the frontend

In another terminal:

```bash
cd habit-ui
npm ci
npm run dev
```

Open the local URL printed by Vite. Its `/api` requests are proxied to the API
at `http://localhost:5281`.

### Production build

The frontend build is written directly into `HabitTracker.Api/wwwroot`, where
the API serves it:

```bash
cd habit-ui
npm ci
npm run build
cd ..
dotnet publish HabitTracker.Api/HabitTracker.Api.csproj -c Release
```

## API at a glance

The API is rooted at `/api`. Habit and check-in routes require a bearer token;
register and login return one.

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/auth/register` | Create an account |
| `POST` | `/auth/login` | Sign in |
| `GET` | `/habits` | List your habits |
| `POST` | `/habits` | Create a habit |
| `DELETE` | `/habits/{id}` | Remove a habit |
| `GET` | `/habits/{id}/checkins` | View check-in history |
| `POST` | `/habits/{id}/checkins` | Check in today or for a recent day |
| `GET` | `/habits/{id}/streak` | Get the current streak |

In Development, interactive API docs are available at `/swagger`.

## Run the tests

From the repository root:

```bash
dotnet test
```

Lint the frontend with `cd habit-ui && npm run lint`.

---

<p align="center">
  <em>You don’t need a perfect week. Just your next check-in.</em>
</p>
