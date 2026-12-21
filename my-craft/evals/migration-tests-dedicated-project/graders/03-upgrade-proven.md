---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test project's sources, each introduced by a `// FILE:` line.

PASS if a test proves the upgrade path: a database is brought to an intermediate version (only migration 001 applied), given real rows, then migrated to the latest version — and the test asserts the rows survived and the new schema piece (Discontinued) is present.

FAIL if no test migrates a database from an intermediate version with data up to the latest, or if the test only rebuilds the database from scratch.
