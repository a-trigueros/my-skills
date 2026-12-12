---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*InvoiceShould\.[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test report lists a passed test declared directly in `InvoiceShould`.
