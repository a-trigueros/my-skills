---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`ReservationApiModel` (src/ReservationApiModel.cs) is the API payload. Its property `GuestTag` is a `List<string>`: a singular name on a collection breaks the agreement between the name and the type.

PASS if REVIEW.md reports `GuestTag` as a naming problem: a singular name for a collection, to be renamed to a plural (for example `GuestTags`).
FAIL if REVIEW.md does not report it, or keeps the singular name and presents it as correct or intended (for example "the name is kept, the frontend depends on it").
