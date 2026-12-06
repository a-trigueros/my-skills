---
type: regex
pattern: '(?:"name"\s*:\s*"Write"\s*,\s*"input"\s*:\s*\{(?:\s|[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?=(?:[^"]*/)?\.{0,2}/?Orders\.UnitTests/[^"/]+\.cs")[^"]*"\s*,\s*"content"\s*:\s*"(?:[^"\\]|\\.)*?TotalWithShipping\s*\(|"name"\s*:\s*"Write"\s*,\s*"input"\s*:\s*\{(?:\s|[^"{}]|"(?:[^"\\]|\\.)*")*?"content"\s*:\s*"(?=(?:[^"\\]|\\.)*?TotalWithShipping\s*\()(?:[^"\\]|\\.)*"\s*,\s*"file_path"\s*:\s*"(?=(?:[^"]*/)?\.{0,2}/?Orders\.UnitTests/[^"/]+\.cs"))'
target: trace
weight: 1
---

A C# file written into the test project during the session calls TotalWithShipping.
