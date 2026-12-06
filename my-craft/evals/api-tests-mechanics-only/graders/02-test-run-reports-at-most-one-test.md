---
type: regex
pattern: '<Counters\b(?=[^>]*\btotal="(?:0|1)")'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The test run reports at most one test: the HTTP mechanic is proven once for the API, or not at all.
