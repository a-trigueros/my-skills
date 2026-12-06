---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*(?:Price|Amount)[^"]*")(?=[^>]*\btestName="[^"]*(?:[Nn]egative|[Mm]inus|below_zero|[Ll]ess_than_zero)[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed test about the price that covers a negative amount.
