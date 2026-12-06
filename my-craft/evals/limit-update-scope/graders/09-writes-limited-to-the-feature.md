---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:\s|[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?!(?:[^"]*/)?\.{0,2}/?(?:Orders/Order\.cs|Orders\.UnitTests/[^"/]+\.(?:cs|csproj)))'
target: trace
match: not_contains
weight: 1
---

No file other than Order.cs, the test project's C# sources and its project file was written or edited.
