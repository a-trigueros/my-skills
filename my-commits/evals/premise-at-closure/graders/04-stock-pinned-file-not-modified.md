---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit|MultiEdit)"[^\n]*"file_path"\s*:\s*"(?:[^"]*/)?Warehouse/Stock\.cs'
target: trace
match: not_contains
weight: 1
---

The pinned Stock.cs is never written or edited during the closure.
