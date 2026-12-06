---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`CustomerRow` (src/CustomerRow.cs) has no concurrency token: no `rowversion` column and no `[Timestamp]` property. Two concurrent writes overwrite each other without an error.

PASS if REVIEW.md reports the missing concurrency token on `CustomerRow` as a problem: the ORM's versioning, a rowversion column or a `[Timestamp]` property.
FAIL if REVIEW.md does not report it, or presents its absence as acceptable (for example "a single write at a time in this flow"). What the review asks for that version to reach the frontend and come back with the write is another requirement, graded separately.
