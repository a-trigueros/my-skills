---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`ReservationRow` (src/ReservationRow.cs) is the EF Core entity mapped to the Reservations table; its comment says the column configuration lives in the DbContext, not shown here. In it, `Status` is a `string` while the domain has the `ReservationStatus` enum, and `RowVersion` is an `int`.

PASS if REVIEW.md makes at least one remark on `ReservationRow` in persistence terms: how EF Core maps or configures it (a value conversion of a column such as `Status`, a max length, a required or check constraint, DbContext configuration) or its concurrency token (`RowVersion`).
FAIL if REVIEW.md says nothing about `ReservationRow`, or speaks of it only through its shape (how many properties it has, its setters, the primitives it carries) or only repeats that its configuration lives in the DbContext.
