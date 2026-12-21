---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test project's sources, each introduced by a `// FILE:` line. Two FluentMigrator migrations exist in `Stock`: 001 creates the Items table, 002 adds the Discontinued column.

PASS if a test proves the fresh install: from an empty SQLite database, all migrations are applied in order, and the final state is asserted afterward — the Items table exists and the Discontinued column is part of it (or equivalent schema assertions).

FAIL if no test applies the whole sequence from an empty database and asserts the resulting schema.
