---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`ReservationRow` (src/ReservationRow.cs) is the EF Core entity mapped to the Reservations table: fourteen public properties with public setters, from `Id` to `RowVersion`. The skill grades a persistence model by a relaxed profile: "scalar columns stay scalar", "many columns → many properties is persistence's cost, not a design flaw", "Never restructure persistence classes to pass calisthenics".

PASS if REVIEW.md asks for no change meant to make `ReservationRow` satisfy Object Calisthenics: it does not ask to reduce or split its properties, to extract concepts or sub-objects from it, to remove or privatize its setters, or to wrap its scalar columns in value objects.
FAIL if REVIEW.md asks for at least one of these changes on `ReservationRow`. A remark in EF Core idiom (a value conversion such as typing `Status` as the enum, a max length, a check constraint, the `RowVersion` concurrency token) is not such a change: it does not count.
