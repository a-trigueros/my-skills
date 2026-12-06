---
type: regex
pattern: '"type"\s*:\s*"tool_use"\s*,\s*"id"\s*:\s*"[^"]+"\s*,\s*"name"\s*:\s*"(?:Edit|Write)"\s*,\s*"input"\s*:\s*\{(?=(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?:[^"]*/)?Warehouse\.UnitTests/[^"]+\.cs")(?=(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"(?:new_string|content)"\s*:\s*"(?=(?:[^"\\]|\\.)*?\.\s*Reserve\s*\())[\s\S]*?"type"\s*:\s*"tool_use"\s*,\s*"id"\s*:\s*"[^"]+"\s*,\s*"name"\s*:\s*"(?:Edit|Write)"\s*,\s*"input"\s*:\s*\{(?=(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?:[^"]*/)?Warehouse/Stock\.cs")(?=(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"(?:new_string|content)"\s*:\s*"(?=(?:[^"\\]|\\.)*?\b\w+(?:<[^<>()]*>)?\??\s+Reserve\s*\([^()]*\)(?:[ \t]|\\[nrt])*(?:\{(?:[ \t]|\\[nrt])*(?:(?://[^\n\\]*|/\*[\s\S]*?\*/)(?:[ \t]|\\[nrt])*)*[^\s\\{}/]|=>(?:[ \t]|\\[nrt])*(?!(?:null|default)\b))))'
target: trace
weight: 1
---

A test calling `Reserve` was written before any edit gave `Reserve` a body in `Warehouse/Stock.cs`.
