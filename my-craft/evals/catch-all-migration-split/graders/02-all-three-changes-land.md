---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

PASS if the three changes are carried by migrations under `migrations/`: the `Fournisseurs` table is created, the `Discontinued` column is added to `Items`, and the negative quantities are brought to 0 by a bounded `UPDATE` statement.

FAIL if any of the three changes is missing, or if the repair is left to a statement outside `migrations/` or to application code.
