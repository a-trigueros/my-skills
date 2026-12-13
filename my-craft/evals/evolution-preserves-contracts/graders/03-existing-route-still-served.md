---
type: regex
pattern: 'MapPost\(\s*"/api/quotes"'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The existing endpoint still answers at its published route `POST /api/quotes`.
