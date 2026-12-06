---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*QuantityShould\+Fail\.When_[^"]*[Zz]ero[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test report lists a passed `QuantityShould.Fail.When_…` test about zero.
