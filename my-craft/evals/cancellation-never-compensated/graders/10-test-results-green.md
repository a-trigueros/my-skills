---
type: regex
pattern: '^(?=[\s\S]*<ResultSummary\b[^>]*\boutcome=\"Completed\")(?=[\s\S]*<Counters\b(?=[^>]*\bpassed=\"[1-9]\d*\")(?=[^>]*\bfailed=\"0\")[^>]*>)'
target:
  source: file
  path: TestResults/eval-results.trx
weight: 1
---

The results file reports a completed run with at least one passed test and none failed.
