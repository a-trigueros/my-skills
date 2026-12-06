---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?(?:(?:public|internal)\s+(?:static\s+)?(?:(?!Result\b)[A-Za-z_]\w*\s*<\s*){0,2}Reservation\s*(?:>\s*)+FindAllConfirmed\s*\(|Reservation\s*\[\s*\]\s+FindAllConfirmed\s*\()'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`FindAllConfirmed` is declared returning a collection of `Reservation` (such as `IEnumerable<Reservation>`, `IReadOnlyList<Reservation>` or an array), not a `Result`.
