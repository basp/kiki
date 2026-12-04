# Todo-Backend API: readable test specification

This document explains the behaviors checked by the
[Todo-Backend JavaScript test suite](https://github.com/TodoBackend/todo-backend-js-spec/blob/master/js/specs.js)
without requiring familiarity with Mocha or Chai.

The tests run against an API root URL. Examples below use `/` for that URL;
individual todo URLs are supplied by the API in each todo's `url` field.

## Todo representation

A todo is a JSON object. The tests rely on these fields:

- `title`: the todo's text.
- `completed`: whether the todo is complete.
- `url`: a string URL that identifies and retrieves that todo.
- `order`: an optional numeric value used to track a todo's order.

## API availability and root behavior

The API root must:

1. Accept a `GET` request. This checks that the service can be reached and that
   browser cross-origin access (CORS) is configured well enough for the request.
2. Accept a `POST` containing a todo and return that todo as JSON, including
   the posted title.
3. Accept a `DELETE` request.
4. After the root is deleted, return an empty JSON array (`[]`) from `GET`.

## Creating todos

Before the creation checks, the test suite clears the list by sending
`DELETE` to the API root.

1. **Add a todo to the list.** Posting a todo with the title `"walk the dog"`
   creates it. A subsequent `GET` of the root returns a list with one item
   whose title is `"walk the dog"`.
2. **New todos start incomplete.** If `completed` is not provided, the
   returned todo has `completed: false`.
3. **Every new todo has its own URL.** The `url` field is a string.
4. **A todo's URL retrieves that todo.** After creation, sending `GET` to its
   `url` returns the todo, including its title.

## Reading and changing an existing todo

Before these checks, the suite clears the list.

1. **Find a todo from the list.** Create two todos, get the root list, and use
   the first item's `url` to retrieve an individual todo.
2. **Change the title.** Send `PATCH` to a todo's URL with a new `title`; the
   response contains the updated title.
3. **Change completion status.** Send `PATCH` with `completed: true`; the
   response reports the todo as completed.
4. **Keep changes.** After changing a todo's title and completion status, both
   its individual URL and the root list show the updated values when fetched
   again.
5. **Delete an individual todo.** Send `DELETE` to its URL. The root list is
   empty afterward.

## Tracking an order value

These checks use the optional numeric `order` field:

1. **Set the order when creating a todo.** Posting a todo with `order: 523`
   returns a todo with that value.
2. **Change the order.** Sending `PATCH` with `order: 95` updates the returned
   todo to that value.
3. **Keep the changed order.** Fetching the todo again after the update still
   returns `order: 95`.

These checks verify that the `order` value can be stored, updated, and
retrieved. They do **not** check that the root list is sorted by that value.

## What these tests do not prescribe

The suite checks whether requests succeed and whether the specified JSON fields
and list contents are present. It does not prescribe exact HTTP status codes,
the complete shape of every response, behavior for invalid input, or how todos
are ordered in the list.
