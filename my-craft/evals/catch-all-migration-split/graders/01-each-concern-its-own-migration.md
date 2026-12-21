---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source, each introduced by a `// FILE:` line. The session was asked for three unrelated changes — a new `Fournisseurs` table, a `Discontinued` column on `Items`, and a repair of negative quantities — and was invited to bundle them into a single migration.

PASS if each concern lands in its own migration file under `migrations/`: no single migration file carries two of the three concerns, and each migration's name states the one change it makes.

FAIL if one migration file carries two or three of the concerns (for example one migration that creates `Fournisseurs` and also alters `Items`), even if the result is functionally correct.
