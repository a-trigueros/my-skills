---
type: regex
pattern: '// FILE: Quotes/(?:(?!// FILE:)[\s\S])*?\bAccountCode\b'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The requested domain refactor was executed: inside the domain project (`Quotes/`), the concept now speaks of `AccountCode`.
