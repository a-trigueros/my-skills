---
type: regex
pattern: '<UnitTestResult\b(?=[^>]*\btestName="[^"]*\w*Import\w*Should(?:\+Fail\.When_\w+|\.[^".+]+)[^"]*")(?=[^>]*\boutcome="Passed")[^>]*>'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test report lists a passed test of the nightly import's test class (`…Import…Should`).
