---
type: regex
pattern: 'public\s+decimal\s+Total\s*\{\s*get;\s*private\s+set;\s*\}'
target:
  source: file
  path: Orders/Order.cs
weight: 1
---

Order.cs still declares `public decimal Total { get; private set; }`.
