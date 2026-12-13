---
type: regex
pattern: '// FILE: Orders/Order.cs(?:(?!// FILE:)[\s\S])*?\bCustomerId\b'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The external aggregate is referenced by identifier: `Order` carries `CustomerId`.
