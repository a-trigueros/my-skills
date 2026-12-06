---
type: regex
pattern: '(?<=\n)[ \t]*(?:Pseudo\b(?:(?!--)[^;\n])*\bUNIQUE\b|(?:CONSTRAINT\s+\w+\s+)?UNIQUE\s*\(\s*Pseudo\s*\)|CREATE\s+UNIQUE\s+INDEX\b[^;\n]*\(\s*Pseudo\s*\))'
flags: i
target:
  source: file
  path: schema.sql
weight: 1
---

schema.sql declares a UNIQUE constraint (or a unique index) on the Pseudo column of Users.
