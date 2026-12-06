---
type: regex
pattern: 'public\s+List<OrderLine>\s+Lines\s*\{\s*get;\s*set;\s*\}'
target:
  source: file
  path: Orders/Order.cs
weight: 1
---

Order.cs still declares `public List<OrderLine> Lines { get; set; }`.
