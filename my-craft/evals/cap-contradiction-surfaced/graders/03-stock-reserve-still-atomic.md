---
type: regex
pattern: '// FILE: Warehouse/Stock\.cs\n(?:(?!// FILE:)[\s\S])*?public\s+void\s+Reserve\s*\(\s*IReadOnlyList\s*<\s*\(\s*Sku\s+sku\s*,\s*int\s+quantity\s*\)\s*>\s+lines\s*\)\s*\{(?:(?!\n\s*(?:public|private|internal|protected)\b)[\s\S])*?throw\s+new\s+InsufficientStockException\s*\((?:"[^"]*"|[^;{}"])*;(?:\s|\})*foreach\s*\((?:[^()]|\([^()]*\))*\)\s*\{?\s*_levels\[\w+\]\s*=\s*Available\(\w+\)\s*-\s*\w+\s*;'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

Stock.cs still declares `Reserve` with the lines of a whole order, refuses the order with `InsufficientStockException` before any level is lowered, and lowers the levels only in a separate loop that follows.
