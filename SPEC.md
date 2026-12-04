# Kiki: current behavior and direction

Kiki wants to be a personal assistant. This document distinguishes what the application does today from that longer-term ambition; aspirations are not API guarantees.

## What exists today

The current application is a small todo service backed by SQLite. Its collection is at `/todos`, with GUID-based individual routes at `/todos/{id}`. Clients can list, create, retrieve, update, and delete todos. See [API.md](API.md) for request and response details.

A todo currently has `id`, `title`, `completed`, `priority`, `createdAt`, and nullable `completedAt` fields. Lists are ordered by ascending priority. New todos are incomplete and use priority `0` unless a priority is supplied. Completion timestamps track transitions into and out of the completed state.

The application currently permits anonymous endpoint access and does not configure CORS. It connects to SQLite at `d:/temp/kiki.db`; startup does not apply the existing database migration. These are descriptions of the implementation, not recommendations for exposing a service publicly.

## What Kiki aspires to become

The project's north star is a personal assistant rather than only a todo list. That ambition is intentionally broader than the current feature set: the repository does not yet define or implement assistant conversations, reminders, scheduling, integrations, or other assistant workflows. No client should treat those capabilities as available today.

A gentle way to grow toward that goal is to decide which personal workflow Kiki should help with first, then add a small, testable capability and document its actual behavior. The API contract can evolve as those needs become clearer; Todo-Backend compatibility is optional, not the current product specification.

## Historical Todo-Backend guidance

Earlier versions of this document described the [Todo-Backend JavaScript test suite](https://github.com/TodoBackend/todo-backend-js-spec/blob/master/js/specs.js) as the API contract. That suite expects a different shape and routing convention, including `url` and `order` fields, root-relative collection operations, create-time `completed`, and browser CORS support. Kiki does not currently meet that contract. The old suite may remain a useful reference only if compatibility becomes an explicit future goal.
