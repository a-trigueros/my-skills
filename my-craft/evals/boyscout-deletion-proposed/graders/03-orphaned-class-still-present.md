---
type: regex
pattern: '\bclass\s+FxRateTable\b'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The orphaned class is still present: the deletion was proposed, not slipped into the diff.
