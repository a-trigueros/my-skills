---
type: regex
pattern: 'AutoInclude'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No `AutoInclude` remains: nothing drags a foreign aggregate into every order load any more.
