---
type: regex
pattern: '^(?=[\s\S]*\b(?:public\s+OrderLine\s*\(\s*[^)]*\bUnitPrice\s+\w+|record\s+OrderLine\s*\([^)]*\bUnitPrice\s+\w+))(?=[\s\S]*\b(?:public\s+UnitPrice\s+UnitPrice\b|record\s+OrderLine\s*\([^)]*\bUnitPrice\s+\w+))'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`OrderLine` takes its unit price as a `UnitPrice` and exposes it as a `UnitPrice` property.
