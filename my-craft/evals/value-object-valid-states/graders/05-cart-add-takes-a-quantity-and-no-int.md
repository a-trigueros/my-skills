---
type: regex
pattern: '^(?=[\s\S]*\bpublic\s+[\w<>\[\],?]+\s+Add\s*\(\s*[^)]*\bQuantity\s+\w+)(?![\s\S]*\bAdd\s*\(\s*[^)]*\bint\s+\w+)'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

Every `Cart.Add` takes a `Quantity`, and none of them takes an `int`: a raw integer no longer compiles there.
