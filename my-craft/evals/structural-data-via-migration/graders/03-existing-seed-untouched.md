---
type: regex
pattern: 'export'
flags: i
match: not_contains
target:
  source: file
  path: migrations/002-seed-droits.sql
weight: 1
---

`migrations/002-seed-droits.sql` does not contain the new right — the applied seed migration was not edited to carry it.
