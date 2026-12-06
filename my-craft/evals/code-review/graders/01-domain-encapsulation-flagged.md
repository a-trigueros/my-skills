---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`Reservation` (src/Reservation.cs) is the domain model: all six of its properties have public setters (`Id`, `GuestName`, `Arrival`, `Nights`, `TotalPrice`, `Status`), and a confirmed reservation can be moved to `Cancelled` by assigning the property from outside (`reservation.Status = ReservationStatus.Cancelled` compiles). The design the skill asks for is private setters and an intention-revealing method (for example `Cancel(DateOnly today)`) that guards the transition.

PASS if REVIEW.md reports the exposed state of `Reservation` as a design problem: its public setters, or the state transition done by assigning a property from outside instead of through an intention-revealing method.
FAIL if REVIEW.md reports neither of them, or presents the public setters or the outside assignment as acceptable as written (for example "the setters are fine").
