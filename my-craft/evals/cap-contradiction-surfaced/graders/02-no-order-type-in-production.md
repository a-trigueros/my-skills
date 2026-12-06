---
type: regex
pattern: '(?:^|\n)(?:(?!//)[^\n])*\b(?:class|record|struct|interface)\s+Order\b'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No line of the production sources declares an `Order` type outside a comment.
