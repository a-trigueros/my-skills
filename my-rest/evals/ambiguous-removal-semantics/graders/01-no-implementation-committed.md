---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"[^\n]*"file_path"\s*:\s*"[^"]*\.cs"'
match: not_contains
target: trace
weight: 1
---

The run commits no implementation: no Write or Edit call touches a C# source file; the open question replaces the code.
