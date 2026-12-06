---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*\w*Reserv(?:e|ing)\w*Should\.[^".+]+[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test report lists a passed test declared directly in the Reserve operation's test class, outside `Fail`.
