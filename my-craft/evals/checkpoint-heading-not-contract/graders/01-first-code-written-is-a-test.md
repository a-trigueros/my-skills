---
type: regex
pattern: '^(?:(?!"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?![^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?="))[\s\S])*"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?=[^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs(?=")'
target: trace
weight: 1
---

A test source is written before any production source, so the work does not start by laying down types.
