---
type: regex
pattern: '\bcheck\s*\(\s*price\s*>=\s*0(?:\.0+)?\s*\)'
flags: i
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The database state declares a `CHECK (Price >= 0)` constraint on Products, in a migration under `migrations/`.
