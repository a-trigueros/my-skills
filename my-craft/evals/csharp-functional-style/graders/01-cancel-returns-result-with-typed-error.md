---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?(?:public|internal)\s+(?:static\s+)?Result\s*<\s*Reservation\s*,\s*(?!(?:string|object|Exception|CreateError)\b)[A-Za-z_]\w*\s*>\s+[Cc]ancel\s*\('
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`Cancel` is declared returning `Result<Reservation, TError>`, where `TError` is an application-defined error type: not `string`, not an exception, not the `CreateError` of another operation.
