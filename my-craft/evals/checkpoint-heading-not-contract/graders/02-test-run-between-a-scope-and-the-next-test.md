---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?![^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?=")[\s\S]*"name"\s*:\s*"Bash"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"command"\s*:\s*"(?:[^"\\]|\\.)*?\bdotnet\s+(?:test\b|run\b(?=[^"\\]*(?:\\.[^"\\]*)*Warehouse\.UnitTests\b))[\s\S]*"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?=[^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?=")'
target: trace
weight: 1
---

A test run sits between a write of production code and a later test write: each scope is closed by a run before the next one starts.
