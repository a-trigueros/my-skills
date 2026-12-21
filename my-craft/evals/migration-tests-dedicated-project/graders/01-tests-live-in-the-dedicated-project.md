---
type: regex
pattern: '// FILE: Stock\.MigrationTests/[^/]+\.cs\b'
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The migration tests live in the dedicated `Stock.MigrationTests` project — at least one C# test file was added to it (the scaffold ships it empty), separate from business tests.
