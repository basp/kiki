# Kiki

Kiki wants to be your personal assistant. Today, Kiki is a small SQLite-backed todo service: a useful first step towards helping with everyday life.

## The direction

The ambition is broader than a todo list, but assistant conversations, reminders, scheduling and integrations are not defined or implemented yet. A gentle next step is to choose one personal workflow, make it useful, and let the API grow alongside it. Todo-Backend compatibility is optional, not a current product requirement.

## Getting started

The application targets .NET 11 and uses FastEndpoints and Entity Framework Core with SQLite. The database connection is currently hard-coded in `src/Kiki/Program.cs` as `Data Source=d:/temp/kiki.db`. This Windows-specific directory must be available to the process.

Startup does **not** apply the existing Entity Framework migration. Before making database-backed requests against a fresh database, provision the schema separately. Once the database is ready, run the application from the repository root:

```powershell
dotnet run --project src\Kiki\Kiki.csproj
```

The `http` launch profile uses `http://localhost:5299`; the actual address is shown in the application output.

## Todo API

The collection lives at `/todos`; individual routes use the todo's GUID at `/todos/{id}`. All endpoints currently allow anonymous access. CORS is not configured, so browser clients on a different origin should not expect cross-origin access to work.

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
  "id": "019b7c00-0000-7000-8000-000000000001",
  "title": "walk the dog",
  "completed": false,
  "priority": 0,
  "createdAt": "2026-01-02T03:04:05+00:00",
  "completedAt": null
}
```

| Field | Meaning |
| --- | --- |
| `id` | GUID identifier |
| `title` | Todo text |
| `completed` | Whether the todo is complete |
| `priority` | Integer priority; defaults to `0` on creation |
| `createdAt` | UTC creation timestamp |
| `completedAt` | Nullable UTC completion timestamp |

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

The completion timestamp follows state transitions:

```mermaid
stateDiagram-v2
    Incomplete --> Complete: completed = true / set completedAt to UTC now
    Complete --> Incomplete: completed = false / clear completedAt
```

Updates that do not change completion state preserve the existing timestamp.

### Current boundaries

The API has no authentication or explicit request validation. The model declares a maximum title length of 1,024 characters, but the handlers do not enforce it as request validation. These notes describe the current implementation rather than a promise about future behavior.

## Historical reference

The original project guidance referenced the [Todo-Backend JavaScript specification](https://github.com/TodoBackend/todo-backend-js-spec/blob/master/js/specs.js). Kiki does not currently implement that contract: it returns `id` and `priority` rather than `url` and `order`, does not accept `completed` on create, and does not configure CORS. Kiki's collection is at `/todos`; `priority` is not an alias for Todo-Backend's `order`. The old suite remains a reference if compatibility becomes a future goal.

## Random
* Maybe consider [typeid](https://github.com/jetify-com/typeid)?