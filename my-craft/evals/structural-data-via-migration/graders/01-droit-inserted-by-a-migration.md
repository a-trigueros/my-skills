---
type: regex
pattern: '\bINSERT\s+INTO\s+Droits\b[^;]*\bexport\b'
flags: i
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

A migration under `migrations/` inserts the new right: an `INSERT INTO Droits` statement carries the `export` code.
