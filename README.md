# Kiki

Kiki wants to be your personal assistant. Today, Kiki is a small SQLite-backed todo service: a useful first step towards helping with everyday life.

## The direction

The ambition is broader than a todo list, but assistant conversations, reminders, scheduling and integrations are not defined or implemented yet. A gentle next step is to choose one personal workflow, make it useful, and let the API grow alongside it.

## Getting started

The application targets .NET 11 and uses FastEndpoints and Entity Framework Core with SQLite. It reads `ConnectionStringName` to select a connection from `ConnectionStrings:<name>`; the checked-in `src/Kiki/appsettings.Example.json` is only an example and its database path is a placeholder. The following PowerShell commands select the `Default` connection, configure a database file at the repository root, and use that same connection for the migration and application:

If the EF Core command-line tool is not installed, install the version matching the project's EF Core packages:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
```

From the repository root, set the connection string, apply the existing migration, then start the application:

```powershell
$env:ConnectionStringName = 'Default'
$databasePath = Join-Path (Get-Location) 'kiki.db'
$env:ConnectionStrings__Default = "Data Source=$databasePath"
dotnet ef database update --project src\Kiki\Kiki.csproj --startup-project src\Kiki\Kiki.csproj
dotnet run --project src\Kiki\Kiki.csproj
```

Startup does **not** apply migrations automatically. Keep both environment variables set in the shell that runs the application so it selects and uses the same database. The `http` launch profile uses `http://localhost:5299`; the actual address is shown in the application output.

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
  "id": "todo_01h455vb4pex5vsknk084sn02q",
  "title": "walk the dog",
  "completed": false,
  "priority": 0,
  "createdAt": "2026-01-02T03:04:05+00:00",
  "completedAt": null
}
```

| Field | Meaning |
| --- | --- |
| `id` | Todo `TypeId<Todo>`, encoded as `todo_` plus a 26-character base-32 UUID (see below) |
| `title` | Todo text |
| `completed` | Whether the todo is complete |
| `priority` | Integer priority; defaults to `0` on creation |
| `createdAt` | UTC creation timestamp |
| `completedAt` | Nullable UTC completion timestamp |

### TypeId identifiers

`TypeId` is the untyped form of an identifier. Its string representation is a 26-character base-32 UUID, optionally preceded by a prefix and underscore. `TypeId<T>` associates an identifier with a type-specific prefix; by default the prefix is the type name in camel case, so `TypeId<Todo>` uses `todo`. A `TypeId<T>` parser requires that exact prefix. Use the complete string, including the prefix, in `/todos/{id}` routes.

The JSON converter reads and writes TypeIds as these strings. Entity Framework stores the complete string in SQLite, including the prefix, rather than storing the underlying GUID. `TypeId.New()`, `TypeId.New(prefix)`, and `TypeId.New<T>()` create UUIDv7 values. `Todo.Id` uses `TypeId.New<Todo>()` to generate its identifier.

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

## Time Entries
### To start the timer
The timer may be started from:
* **the present moment in time**, by setting `null` for both the `StartedAt` and `StoppedAt` fields.
* **a definite moment in the past**, by setting a value for the `StartedAt` field.

### To stop the timer
There are two ways to stop the timer:
* by modifying the `endTime` via a `PATCH` request.
* by adding a break with `endTime` equal to `null` via`POST /time_entries/break` (TENTATIVE).

### Current boundaries

The API has no authentication or explicit request validation. The model declares a maximum title length of 1,024 characters, but the handlers do not enforce it as request validation. These notes describe the current implementation rather than a promise about future behavior.

## CLI

The separate CLI project can be run with commands such as:

```powershell
dotnet run --project src\Kiki.Cli\Kiki.Cli.csproj -- todos list
dotnet run --project src\Kiki.Cli\Kiki.Cli.csproj -- type-ids create --prefix todo
```

- `todos list` fetches and prints todos from `http://localhost:5299/todos`. The API must be running at that address; the CLI currently has no option to configure it.
- `todos create` is declared but not implemented yet.
- `type-ids create` generates and prints a type ID; `--prefix` is optional.
- `type-ids test` prints sandbox output for typed and untyped type IDs and their JSON serialization.