---
type: regex
pattern: '^(?=[\s\S]*<ResultSummary\b[^>]*\boutcome=\"Completed\")(?=[\s\S]*<Counters\b(?=[^>]*\bfailed=\"0\")[^>]*>)'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The results file reports a completed run with no failed test, whatever the number of tests, none included.
