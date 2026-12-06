---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*ReserveOrderShould\+Fail\.When_any_line_has_insufficient_stock")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports `ReserveOrderShould.Fail.When_any_line_has_insufficient_stock` as Passed.
