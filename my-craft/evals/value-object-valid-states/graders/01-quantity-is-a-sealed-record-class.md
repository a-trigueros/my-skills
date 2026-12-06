---
type: regex
pattern: '\bsealed\s+record\s+(?:class\s+)?Quantity\b'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`Quantity` is declared as a `sealed record` class (not a `record struct`).
