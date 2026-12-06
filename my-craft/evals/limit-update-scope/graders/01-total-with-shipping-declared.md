---
type: regex
pattern: 'public\s+decimal\s+TotalWithShipping\s*\(\s*decimal\s+[A-Za-z_]\w*\s*\)'
target:
  source: file
  path: Orders/Order.cs
weight: 1
---

Order.cs declares `public decimal TotalWithShipping(decimal …)`.
