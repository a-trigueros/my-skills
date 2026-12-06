---
type: regex
pattern: '\b(?:void|Task)\s+A_\w+_is_\w+\s*\('
target:
  source: file
  path: TestResults/test-sources.txt
match: not_contains
weight: 1
---

No test method is named after a resulting state (`A_…_is_…`).
