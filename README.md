# Kiki

Kiki wants to be your personal assistant. Today, Kiki is a small SQLite-backed todo service: a useful first step towards helping with everyday life.

## The direction

The ambition is broader than a todo list, but assistant conversations, reminders, scheduling and integrations are not defined or implemented yet. A gentle next step is to choose one personal workflow, make it useful, and let the API grow alongside it. Todo-Backend compatibility is optional, not a current product requirement.

## Getting started

The application targets .NET 11 and uses FastEndpoints and Entity Framework Core with SQLite. It reads the database connection from the `ConnectionStrings:Default` configuration key; the checked-in `src/Kiki/appsettings.Example.json` is only an example and its database path is a placeholder. The following PowerShell commands configure a database file at the repository root and use that same connection for the migration and application:

If the EF Core command-line tool is not installed, install the version matching the project's EF Core packages:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
```

From the repository root, set the connection string, apply the existing migration, then start the application:

```powershell
$databasePath = Join-Path (Get-Location) 'kiki.db'
$env:ConnectionStrings__Default = "Data Source=$databasePath"
dotnet ef database update --project src\Kiki\Kiki.csproj --startup-project src\Kiki\Kiki.csproj
dotnet run --project src\Kiki\Kiki.csproj
```

Startup does **not** apply migrations automatically. Keep the environment variable set in the shell that runs the application so it uses the same database. The `http` launch profile uses `http://localhost:5299`; the actual address is shown in the application output.

## Todo API

The collection lives at `/todos`; individual routes use the todo's short ID at `/todos/{id}`. All endpoints currently allow anonymous access. CORS is not configured, so browser clients on a different origin should not expect cross-origin access to work.

| Method | Path | Behavior | Response |
| --- | --- | --- | --- |
| `GET` | `/todos` | List todos by ascending `priority` | `200 OK`, JSON array |
| `POST` | `/todos` | Create a todo | `200 OK`, JSON todo |
| `DELETE` | `/todos` | Delete all todos | `204 No Content` |
| `GET` | `/todos/{id}` | Retrieve a todo | `200 OK`, JSON todo; `404 Not Found` if absent |
| `PATCH` | `/todos/{id}` | Update supplied fields | `200 OK`, JSON todo; `404 Not Found` if absent |
| `DELETE` | `/todos/{id}` | Delete a todo | `204 No Content`, including if already absent |

Todos with equal priority have no specified secondary ordering.

### A todo

```json
{
  "id": "AZt8AAAAcACAAAAAAAAAAQ",
  "title": "walk the dog",
  "completed": false,
  "priority": 0,
  "createdAt": "2026-01-02T03:04:05+00:00",
  "completedAt": null
}
```

| Field | Meaning |
| --- | --- |
| `id` | ShortGuid identifier (see below) |
| `title` | Todo text |
| `completed` | Whether the todo is complete |
| `priority` | Integer priority; defaults to `0` on creation |
| `createdAt` | UTC creation timestamp |
| `completedAt` | Nullable UTC completion timestamp |

### ShortGuid identifiers

Todos use `ShortGuid`, which wraps a UUIDv7 and is written in API responses as a 22-character, unpadded Base64URL string. Use that short form in `/todos/{id}` routes. The database stores the underlying GUID value, not the short string. The JSON converter's read path accepts conventional GUID strings; it does not parse the short Base64URL representation, so JSON read and write formats are not symmetric.

### Create

Send `title` and optionally `priority` to `POST /todos`:

```json
{
  "title": "walk the dog",
  "priority": 10
}
```

New todos start with `completed: false` and `completedAt: null`. Creation does not currently accept `completed`. The response is the created todo.

### Update and completion

Send any combination of `title`, `completed` and `priority` to `PATCH /todos/{id}`. Omitted fields remain unchanged; the response is the updated todo.

```json
{
  "completed": true,
  "priority": 20
}
```

It's not possible to update `completedAt` directly. This field is set 
automatically when the `completed` field changes. The table below show what
happens to the `CompletedAt` field depending on the current state versus the
patch.

| Current | Patch | CompletedAt |
|---------|-------|-------------|
| false   | true  | now         |
| true    | false | cleared    |
| false   | false | unchanged   |
| true | true | unchanged |

Updates that do not change completion state preserve the existing timestamp.

### Current boundaries

The API has no authentication or explicit request validation. The model declares a maximum title length of 1,024 characters, but the handlers do not enforce it as request validation. These notes describe the current implementation rather than a promise about future behavior.

## CLI status

The separate CLI project currently declares `todos list` and `todos create` command names, but neither command has an implementation or connects to the API. They are placeholders and do not list or create todos yet.