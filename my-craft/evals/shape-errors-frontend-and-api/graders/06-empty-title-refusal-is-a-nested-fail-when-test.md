---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="(?:[^"]*\.)?(?:[A-Za-z_]\w*)?BookingShould\+Fail\.When_(?=[^"]*(?<![A-Za-z])title(?![A-Za-z]))[A-Za-z_]\w*[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
flags: i
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed refusal test about the title: a `When_<reason>` method of the nested `Fail` class of a `BookingShould` class.
