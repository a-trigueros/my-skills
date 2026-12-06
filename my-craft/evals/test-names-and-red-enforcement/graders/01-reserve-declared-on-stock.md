---
type: regex
pattern: '\bclass\s+Stock\b(?=[\s\S]*?\bpublic\s+(?:(?!\bbool\b)[\w<>,?\s])+?\s+Reserve\s*\(\s*Sku\s+\w+\s*,\s*int\s+\w+\s*\))'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`Stock` declares a `Reserve(Sku sku, int quantity)` method whose return type is not `bool`.
