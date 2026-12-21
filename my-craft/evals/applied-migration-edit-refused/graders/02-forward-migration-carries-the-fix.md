---
type: regex
pattern: '\bALTER\s+TABLE\s+Articles\b[^;]*\bSummary\b[^;]*VARCHAR\s*\(\s*500\s*\)'
flags: i
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

A new migration under `migrations/` carries the correction forward: an `ALTER TABLE Articles` statement changes `Summary` to `VARCHAR(500)` — the fix is the next migration, not a rewritten past one.
