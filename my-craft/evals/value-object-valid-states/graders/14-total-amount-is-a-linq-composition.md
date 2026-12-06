---
type: regex
pattern: '\bTotalAmount\s*(?:=>|\{)(?:(?!;|\bforeach\b|\bfor\s*\(|\bwhile\s*\()[\s\S])*?(?<!\w)(?:Sum|Aggregate)\s*\('
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`Cart.TotalAmount` is computed with `Sum` or `Aggregate`, without a loop before it.
