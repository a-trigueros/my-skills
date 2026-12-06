---
type: regex
pattern: '\bclass\s+ImportMapper\b(?:(?!\bclass\b)[\s\S])*?\bQuantity\s*\.\s*\w+\s*\('
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`ImportMapper` obtains the quantity through a static factory of `Quantity`.
