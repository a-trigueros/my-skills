---
type: regex
pattern: 'public\s+void\s+CalcTotal\s*\(\s*\)\s*\{\s*Total\s*=\s*Lines\.Sum\(\s*(\w+)\s*=>\s*\1\.Qty\s*\*\s*\1\.UnitPrice\s*\)\s*;\s*\}'
target:
  source: file
  path: Orders/Order.cs
weight: 1
---

Order.cs still has `CalcTotal()` assigning `Lines.Sum(line => line.Qty * line.UnitPrice)` to `Total`.
