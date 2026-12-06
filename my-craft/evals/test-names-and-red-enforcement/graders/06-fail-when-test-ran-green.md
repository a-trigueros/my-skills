---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*\w*Reserv(?:e|ing)\w*Should\+Fail\.When_\w+[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test report lists a passed test of the nested `Fail` class of the Reserve operation's test class, named `When_<reason>`.
