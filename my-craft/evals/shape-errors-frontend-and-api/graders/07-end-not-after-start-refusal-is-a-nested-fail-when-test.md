---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="(?:[^"]*\.)?(?:[A-Za-z_]\w*)?BookingShould\+Fail\.When_(?=[^"]*(?<![A-Za-z])ends?(?![A-Za-z]))(?=[^"]*(?<![A-Za-z])starts?(?![A-Za-z]))[A-Za-z_]\w*[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
flags: i
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed refusal test about the dates: a `When_<reason>` method, naming the end and the start, of the nested `Fail` class of a `BookingShould` class.
