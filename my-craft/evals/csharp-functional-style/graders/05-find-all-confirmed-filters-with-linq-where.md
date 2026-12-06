---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?FindAllConfirmed\s*\([^)]*\)\s*(?:=>|\{)\s*(?:(?!\bforeach\b|\bfor\s*\()[^;{}])*(?:\bWhere\s*\(|\bfrom\s+\w+\s+in\b[^;]*\bwhere\b)'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`FindAllConfirmed` filters the reservations with LINQ `Where` in its first statement, and runs no loop before it.
