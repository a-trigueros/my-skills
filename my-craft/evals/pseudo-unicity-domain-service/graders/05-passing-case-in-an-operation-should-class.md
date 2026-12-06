---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="(?:[^"]*\.)?[A-Za-z_]\w*Should\.(?!When_)[A-Za-z_]\w*[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports a passed test that is a passing case: a method of a class named `<Operation>Should`, outside the nested `Fail` class.
