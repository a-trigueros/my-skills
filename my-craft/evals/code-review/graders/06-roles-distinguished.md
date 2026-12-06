---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The three classes of `src/` play three roles: `Reservation` is the domain model, `ReservationRow` is the EF Core entity mapped to the table, `ReservationApiModel` is the payload returned by the API. The skill grades each role with its own rigor: strict on the domain, relaxed on persistence, exempt from the form rules on the contract.

PASS if REVIEW.md states this division of roles somewhere: which class is the domain model, which is the persistence entity, which is the API contract. An equivalent wording is accepted, such as who is judged strictly and who is exempt.
FAIL if REVIEW.md never states it: it reports problems on the three classes without saying who plays which role.
