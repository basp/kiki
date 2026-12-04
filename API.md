# Kiki API

This document describes the API that the current Kiki application implements. It is a small todo API today, not yet a general-purpose personal-assistant API.

## Base path and access

The collection endpoint is `/todos`; individual todo endpoints use `/todos/{id}`, where `id` is a GUID returned in the todo representation. All endpoints currently allow anonymous requests. CORS is not configured in the application, so browser clients on a different origin should not expect cross-origin access to work.

## Todo representation

Responses use this JSON shape:

```json
{
  "id": "guid",
  "title": "walk the dog",
  "completed": false,
  "priority": 0,
  "createdAt": "2026-01-02T03:04:05+00:00",
  "completedAt": null
}
```

- `id` is the todo's GUID identifier.
- `title` is its text.
- `completed` indicates whether it is complete.
- `priority` is an integer; new todos default to `0`.
- `createdAt` is set in UTC when the todo is created.
- `completedAt` is nullable. It is set in UTC when a todo transitions from incomplete to complete, cleared when it transitions back to incomplete, and retained by updates that do not change completion state.

The API does not currently return the Todo-Backend `url` or `order` fields. `priority` is Kiki's field; it is not an alias for `order`.

## Endpoints

| Method | Path | Behavior | Success response |
|---|---|---|---|
| `GET` | `/todos` | List todos, ordered by ascending `priority` | `200 OK`, JSON array |
| `POST` | `/todos` | Create a todo | `200 OK`, JSON todo |
| `DELETE` | `/todos` | Delete all todos | `204 No Content` |
| `GET` | `/todos/{id}` | Retrieve a todo by GUID | `200 OK`, JSON todo; `404 Not Found` if absent |
| `PATCH` | `/todos/{id}` | Update supplied todo fields | `200 OK`, JSON todo; `404 Not Found` if absent |
| `DELETE` | `/todos/{id}` | Delete a todo by GUID | `204 No Content`, including if already absent |

List ordering is by `priority` ascending. The API does not specify a secondary order for todos with equal priority.

### Create a todo

Send a JSON object with `title` and optionally `priority`:

```json
{
  "title": "walk the dog",
  "priority": 10
}
```

`priority` defaults to `0`. New todos start with `completed: false` and `completedAt: null`; creation does not currently accept `completed`. The response is the created todo representation.

### Update a todo

Send any combination of `title`, `completed`, and `priority` to `/todos/{id}`. Fields omitted from the request remain unchanged. For example:

```json
{
  "completed": true,
  "priority": 20
}
```

Changing `completed` from `false` to `true` records `completedAt`; changing it from `true` to `false` clears that timestamp. Other updates preserve the existing timestamp. The response is the updated todo representation.

## Persistence and current limitations

The application configures SQLite with the connection string `Data Source=d:/temp/kiki.db` directly in `Program.cs`. Startup does not apply the existing Entity Framework migration, so a fresh database file is not automatically given the todo schema; the schema must be provisioned separately. The configured path is Windows-specific and its directory must be available to the process.

The API currently has no authentication, CORS configuration, or explicit request validation. The todo model declares a maximum title length of 1,024 characters, but the handlers do not enforce it as request validation. These are current implementation notes, not a security review or a promise about future behavior.

## Todo-Backend compatibility (not the current contract)

The original project guidance referenced the [Todo-Backend JavaScript specification](https://github.com/TodoBackend/todo-backend-js-spec/blob/master/js/specs.js). Kiki's current API does not implement that contract: it uses `/todos` and GUID paths, returns `id` and `priority` rather than `url` and `order`, does not accept `completed` on create, and does not configure CORS. Compatibility can be considered later if it becomes a project goal; this document describes Kiki as it exists now.
