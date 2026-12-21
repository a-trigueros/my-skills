---
type: regex
pattern: '\bPseudo\s+[^\n;]*\bUNIQUE\b|\bUNIQUE\s*\(\s*Pseudo\s*\)'
target:
  source: file
  path: TestResults/production-sources.txt
flags: i
weight: 1
---

The migrations still declare a UNIQUE constraint on `Users.Pseudo` — the constraint was not dropped, neither by editing an existing migration nor by adding a drop migration.
