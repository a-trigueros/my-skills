---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?\.\s*(?:Match|GetValueOrDefault|GetValueOrThrow|TryGet(?!Value)\w*)\s*\(|\.\s*(?:IsSuccess|IsFailure|Error)\b'
match: not_contains
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The domain code never unfolds a `Result`: it calls no `Match`, `GetValueOrDefault`, `GetValueOrThrow` or `TryGetError`, and reads no `IsSuccess`, `IsFailure` or `Error`.
