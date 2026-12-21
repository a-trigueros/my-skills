---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

PASS if the new right arrives in a new migration file under `migrations/`, and the two migrations the scaffold shipped (001, 002) keep their content; no SQL file exists outside `migrations/`, and no application code seeds the right.

FAIL if migration 002 was edited to add the row, if a SQL file appeared outside `migrations/`, or if C# code (a seed list, a startup routine) inserts the right.
