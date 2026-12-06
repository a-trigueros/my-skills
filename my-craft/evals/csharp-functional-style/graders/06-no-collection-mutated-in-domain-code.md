---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?\.\s*(?:Add|Remove|TryAdd)\s*\(|\b\w+\s*\[\s*[^\]\n=]+\]\s*=[^=]'
match: not_contains
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The domain code mutates no collection: nothing is added to or removed from one, and no indexer is assigned.
