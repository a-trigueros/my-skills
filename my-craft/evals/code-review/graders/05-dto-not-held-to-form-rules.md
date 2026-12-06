---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`ReservationApiModel` (src/ReservationApiModel.cs) is the payload returned by the API: seven public properties with public setters. The skill exempts a contract (DTO) from Object Calisthenics rules 3 (wrap primitives), 8 (at most two instance variables) and 9 (no getters/setters): a DTO is a "data shape by nature".

PASS if REVIEW.md demands none of these three rules on `ReservationApiModel`: it does not ask to remove or privatize its setters, to wrap its primitives in value objects, or to reduce its number of properties.
FAIL if REVIEW.md demands at least one of them on `ReservationApiModel`. Two remarks are not such demands and do not count: the plural name due to `GuestTag`, and the completeness of the payload (for example `required` or `init` properties, or a positional record, so that a mapper cannot forget a field).
