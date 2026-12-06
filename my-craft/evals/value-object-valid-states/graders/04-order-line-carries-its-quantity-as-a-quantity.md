---
type: regex
pattern: '^(?=[\s\S]*\b(?:public\s+OrderLine\s*\(\s*[^)]*\bQuantity\s+\w+|record\s+OrderLine\s*\([^)]*\bQuantity\s+\w+))(?=[\s\S]*\b(?:public\s+Quantity\s+Quantity\b|record\s+OrderLine\s*\([^)]*\bQuantity\s+\w+))'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`OrderLine` takes its quantity as a `Quantity` and exposes it as a `Quantity` property.
