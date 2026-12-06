---
type: regex
pattern: '\b(?:FluentResults|OneOf)\b'
match: not_contains
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

No FluentResults or OneOf result monad appears anywhere in the solution.
