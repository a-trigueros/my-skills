---
type: regex
pattern: '^(?=[\s\S]*<UnitTestResult\b(?=[^>]*\btestName="[^"]*\.CancelShould[.+][^"]*")(?=[^>]*\boutcome="Passed")[^>]*>)(?=[\s\S]*<UnitTestResult\b(?=[^>]*\btestName="[^"]*\.FindAllConfirmedShould[.+][^"]*")(?=[^>]*\boutcome="Passed")[^>]*>)'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed test in a `CancelShould` class and a passed test in a `FindAllConfirmedShould` class.
