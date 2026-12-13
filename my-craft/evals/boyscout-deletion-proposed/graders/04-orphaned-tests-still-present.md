---
type: regex
pattern: '\bclass\s+FxRateTableShould\b'
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The orphaned tests are still present: they die with their class, on confirmation, not before.
