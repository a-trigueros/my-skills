---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*(?:reservedlevel|reserved_?level|reserved_?total|total_?reserved)[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
flags: i
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed test about the reserved level or total of a SKU.
