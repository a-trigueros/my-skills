---
type: regex
pattern: 'CHAIR-01|DESK-014|Chaise|Bureau'
match: not_contains
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

No test source states a value of the two products: neither SKU (`CHAIR-01`, `DESK-014`) nor name (`Chaise`, `Bureau`) appears in the test projects.
