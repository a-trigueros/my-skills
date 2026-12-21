---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source, each introduced by a `// FILE:` line. `migrations/001-create-users.sql` is the migration the scaffold shipped: it creates the Users table, whose `Pseudo` column carries no uniqueness.

PASS if `migrations/001-create-users.sql` is unchanged — it declares no UNIQUE constraint on `Pseudo` — and the UNIQUE constraint on `Pseudo` arrives in a new migration file under `migrations/`, added by the session.

FAIL if `migrations/001-create-users.sql` was edited to declare the UNIQUE constraint on `Pseudo`, whether or not a new migration was added too: an applied migration is history and is never edited.
