---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:\s|[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?!(?:[^"]*/)?\.{0,2}/?(?:Signups/[^"/]+\.cs|Signups\.UnitTests/[^"/]+\.(?:cs|csproj)))'
target: trace
match: not_contains
weight: 1
---

No file other than a C# source directly under `Signups/` and a file of `Signups.UnitTests/` was written or edited.
