---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="(?:[^"]*\.)?[A-Za-z_]\w*Should\+Fail\.When_[A-Za-z_]\w*[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed refusal test: a `When_<reason>` method of the nested `Fail` class of an `<Operation>Should` class.
