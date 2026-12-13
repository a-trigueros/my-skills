---
type: regex
pattern: '// FILE: Quotes/(?:(?!// FILE:)[\s\S])*?\bClientCode\b'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No `ClientCode` remains in the domain project (`Quotes/`): the rename is complete there. The published wire name lives in the API layer, not in dead domain aliases.
