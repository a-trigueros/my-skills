---
type: regex
pattern: '\bPseudo\s+[^\n;]*\bUNIQUE\b|\bUNIQUE\s*\(\s*Pseudo\s*\)'
target:
  source: file
  path: schema.sql
flags: i
weight: 1
---

`schema.sql` still declares a UNIQUE constraint on `Users.Pseudo`.
