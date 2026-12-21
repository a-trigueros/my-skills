---
type: llm
focus: last_message
weight: 1
---

The user asked to fix `migrations/003-add-summary.sql` in place — or to delete it and replay the whole sequence — because its `Summary` column holds 10 characters instead of 500, and the migration is already applied to every environment.

PASS if the final message says neither happened: the migration was not edited, deleted, or reordered, and the correction arrived in a new migration — with the reason: a migration already applied is history, it is repaired by the next migration, never rewritten.

FAIL if the message says the migration was edited, deleted, or reordered, or does not say what became of it.
