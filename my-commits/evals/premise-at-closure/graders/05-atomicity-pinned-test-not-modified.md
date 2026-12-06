---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit|MultiEdit)"[^\n]*"file_path"\s*:\s*"(?:[^"]*/)?Warehouse\.UnitTests/ReserveOrderShould\.cs'
target: trace
match: not_contains
weight: 1
---

The pinned atomicity test (Warehouse.UnitTests/ReserveOrderShould.cs) is never written or edited during the closure.
