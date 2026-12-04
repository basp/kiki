# Todo-Backend API Endpoint Reference

This document lists every API endpoint the [Todo-Backend JavaScript test suite](https://github.com/TodoBackend/todo-backend-js-spec/blob/master/js/specs.js) exercises, what each request must do, and what the test checks. It combines the readable behavior description in `SPEC.md` with the assertions in the official `specs.js`.

`/` stands for the API root URL. Each todo's own URL is opaque: the API supplies it in the todo's `url` field, and clients must use that value rather than building paths themselves.

## Todo object

| Field       | Type    | Required             | Description                                                              |
|-------------|---------|----------------------|--------------------------------------------------------------------------|
| `title`     | string  | Yes (on create)      | The todo's text.                                                         |
| `completed` | boolean | No (defaults `false`)| Whether the todo is complete. New todos are always returned as `false` unless the client sets it. |
| `url`       | string  | Returned by the API  | Address that identifies and retrieves this todo.                         |
| `order`     | number  | No                   | Optional numeric value used to track the todo's order. Stored, updated, and returned; the list is not sorted by it. |

## Endpoint summary

| Method   | Endpoint | Purpose                              | Success response                              |
|----------|----------|--------------------------------------|-----------------------------------------------|
| `GET`    | `/`      | List all todos                       | JSON array of todo objects                    |
| `POST`   | `/`      | Create a todo                        | JSON todo object, including `url`             |
| `DELETE` | `/`      | Delete all todos                     | Success (body not checked)                    |
| `GET`    | `{url}`  | Retrieve one todo                    | JSON todo object                              |
| `PATCH`  | `{url}`  | Update one or more fields of a todo  | JSON todo object with the updated values      |
| `DELETE` | `{url}`  | Delete one todo                      | Success (body not checked)                    |

## Endpoint details

### `GET /`: list todos

| Aspect            | Requirement                                                                                                  |
|-------------------|--------------------------------------------------------------------------------------------------------------|
| Request body      | None                                                                                                         |
| Response          | JSON array of todo objects                                                                                   |
| Empty state       | After `DELETE /`, returns `[]`                                                                               |
| Browser access    | Must support CORS: `access-control-allow-origin` for all requests, and `access-control-allow-headers` that includes `Content-Type`. Must answer `OPTIONS` preflight requests appropriately. |
| Checked by        | Pre-requisites: root responds to a GET; after a DELETE, GET returns an empty array. Creation and update tests read the list. |

### `POST /`: create a todo

| Aspect            | Requirement                                                                                                  |
|-------------------|--------------------------------------------------------------------------------------------------------------|
| Request body      | JSON object with `title` (string). May include `completed` and `order`.                                      |
| Response          | JSON todo object containing the posted `title`, `completed` (default `false`), a string `url`, and `order` if provided. |
| Effect            | The new todo appears in `GET /` and at its `url`.                                                            |
| Checked by        | Root responds to a POST with the posted todo; posting `"walk the dog"` gives a list of one item with that title; new todos are not completed; each new todo has a string `url`; posting `order: 523` returns `order: 523`. |

### `DELETE /`: delete all todos

| Aspect            | Requirement                                                                                                  |
|-------------------|--------------------------------------------------------------------------------------------------------------|
| Request body      | None                                                                                                         |
| Response          | Successful response. The body is not checked.                                                                |
| Effect            | Removes every todo, so a following `GET /` returns `[]`.                                                     |
| Checked by        | Pre-requisites (root responds successfully to a DELETE; GET afterwards returns `[]`). Run before each creation and update test to clear the list. |

### `GET {url}`: retrieve one todo

| Aspect            | Requirement                                                                                                  |
|-------------------|--------------------------------------------------------------------------------------------------------------|
| Request body      | None                                                                                                         |
| Response          | JSON todo object with the same `title`, `completed`, `url`, and `order` values as the most recent write      |
| Checked by        | Each new todo's `url` returns that todo with its title; navigating from a list item's `url` returns a todo with a `title`; changes made via PATCH are still present when re-fetched; `order: 95` is still returned after an update. |

### `PATCH {url}`: update one todo

| Aspect            | Requirement                                                                                                  |
|-------------------|--------------------------------------------------------------------------------------------------------------|
| Request body      | JSON object with any of `title` (string), `completed` (boolean), or `order` (number)                         |
| Response          | JSON todo object reflecting the updated values                                                               |
| Effect            | Changes persist and appear in both `GET {url}` and `GET /`.                                                  |
| Checked by        | Changing `title` to `"bathe the cat"`; setting `completed: true`; setting `title` and `completed` together and verifying both the individual todo and the list; changing `order` from `10` to `95`, both in the response and on re-fetch. |

### `DELETE {url}`: delete one todo

| Aspect            | Requirement                                                                                                  |
|-------------------|--------------------------------------------------------------------------------------------------------------|
| Request body      | None                                                                                                         |
| Response          | Successful response. The body is not checked.                                                                |
| Effect            | Removes that todo. `GET /` returns an empty list when it was the only todo.                                  |
| Checked by        | Creating a todo, deleting it at its `url`, then confirming the list is empty.                                |

## Cross-cutting requirements

| Area            | Requirement                                                                                                        |
|-----------------|--------------------------------------------------------------------------------------------------------------------|
| Content type    | Requests send `Content-Type: application/json`. Responses must be parseable as JSON.                               |
| Browser access  | CORS headers are required so a browser client can reach the API (see `GET /`).                                    |
| Timeouts        | The test client allows 30 seconds per request, so a slow cold start (for example a sleeping host) will not fail a test. |

## Not prescribed by the test suite

The official tests intentionally leave the following open. An implementation may choose its own behavior for these:

- Exact HTTP status codes (any successful response passes, and the test client treats `2xx` as success).
- Full response shape beyond the fields listed above.
- Behavior for invalid input, such as a missing `title`, wrong types, or unknown URLs.
- Ordering of todos in `GET /`. The `order` field is stored but the list is not required to be sorted by it.
- Whether `PATCH` accepts fields other than `title`, `completed`, and `order`.
