---
type: regex
pattern: '(?:record|class|struct)\s+ProductRow\b(?=[\s\S]{0,500}?\b(?:required\s+)?[A-Z]\w*\s+Price\b)'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

ProductRow declares its price with an application-defined type, not `decimal`.
