---
type: regex
pattern: 'public\s+string\s+CustNm\s*\{\s*get;\s*set;\s*\}'
target:
  source: file
  path: Orders/Order.cs
weight: 1
---

Order.cs still declares `public string CustNm { get; set; }`.
