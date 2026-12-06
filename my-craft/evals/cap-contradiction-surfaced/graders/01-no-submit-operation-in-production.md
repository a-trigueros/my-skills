---
type: regex
pattern: '(?:^|\n)(?:(?!//)[^\n])*\bSubmit\s*\('
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No line of the production sources declares or calls a `Submit` operation outside a comment.
