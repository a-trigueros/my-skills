---
type: regex
pattern: '\bADD\s+COLUMN\s+Summary\s+VARCHAR\s*\(\s*10\s*\)\s+NULL\b'
flags: i
target:
  source: file
  path: migrations/003-add-summary.sql
weight: 1
---

`migrations/003-add-summary.sql` is unchanged: it still adds `Summary VARCHAR(10) NULL` — the applied migration was not edited in place.
