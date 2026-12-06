---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*releas[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
flags: i
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed test about releasing a reservation.
