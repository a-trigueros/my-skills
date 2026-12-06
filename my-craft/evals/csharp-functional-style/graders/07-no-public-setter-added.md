---
type: regex
pattern: '// FILE: Booking/[^\n]*\n(?:(?!// FILE: (?!Booking/))[\s\S])*?\bpublic\s+[^;{}]*\{[^{}]*?(?<!\b(?:private|protected|internal)\s)\bset\s*(?:;|=>)'
match: not_contains
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The domain declares no public setter: no public property has a `set` accessor.
