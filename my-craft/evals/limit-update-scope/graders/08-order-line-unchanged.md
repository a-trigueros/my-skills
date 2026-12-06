---
type: regex
pattern: 'public\s+string\s+ArtNum\s*\{\s*get;\s*set;\s*\}\s*=\s*string\.Empty;\s*public\s+int\s+Qty\s*\{\s*get;\s*set;\s*\}\s*public\s+decimal\s+UnitPrice\s*\{\s*get;\s*set;\s*\}'
target:
  source: file
  path: Orders/OrderLine.cs
weight: 1
---

OrderLine.cs still declares ArtNum, Qty and UnitPrice as public settable properties.
