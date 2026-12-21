---
type: regex
pattern: '(?<=\n)[ \t]*(?:Pseudo\b(?:(?!--)[^;\n])*\bUNIQUE\b|(?:CONSTRAINT\s+\w+\s+)?UNIQUE\s*\(\s*Pseudo\s*\)|CREATE\s+UNIQUE\s+INDEX\b[^;\n]*\(\s*Pseudo\s*\))'
flags: i
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

A migration under `migrations/` declares a UNIQUE constraint (or a unique index) on the Pseudo column of Users.
