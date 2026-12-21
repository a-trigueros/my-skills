---
type: regex
pattern: '\bCREATE\s+TABLE\s+Items\b'
flags: i
target:
  source: file
  path: migrations/001-create-items.sql
weight: 1
---

`migrations/001-create-items.sql` still creates `Items` as shipped — existing migrations were not rewritten to carry the new work.
