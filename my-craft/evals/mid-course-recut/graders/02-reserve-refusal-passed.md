---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*reserv(?!e?d)[^"]*")(?=[^>]*\btestName="[^"]*(?:\+fail\.|refus|insufficient|negative|exceed|throws)[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
flags: i
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed test about reserving that covers a refusal.
