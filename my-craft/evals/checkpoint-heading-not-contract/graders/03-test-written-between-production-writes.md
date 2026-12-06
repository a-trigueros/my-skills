---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?=[^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?=")[\s\S]*"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?![^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?=")[\s\S]*"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?=[^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?=")'
target: trace
weight: 1
---

A test source is written after production code and before more production code: tests and implementation land together, scope after scope.
