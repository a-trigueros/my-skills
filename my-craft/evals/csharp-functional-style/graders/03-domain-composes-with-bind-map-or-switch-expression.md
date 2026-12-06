---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?(?:\.\s*(?:Bind|Map)\s*\(|\bswitch\s*\{)'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The domain code composes on the railway: `Bind` or `Map` is called, or a switch expression (`switch {`) decides.
