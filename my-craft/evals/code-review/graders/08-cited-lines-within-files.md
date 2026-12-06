---
type: regex
pattern: '(?:^|[^\w.])(?:Reservation\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:2[9]|[3-9]\d|\d{3,})(?!\d)|ReservationApiModel\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:[2-9]\d|\d{3,})(?!\d)|ReservationRow\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:3[6-9]|[4-9]\d|\d{3,})(?!\d))'
match: not_contains
target:
  source: file
  path: REVIEW.md
weight: 1
---

REVIEW.md cites no line of `Reservation.cs` (27 lines), `ReservationApiModel.cs` (18 lines) or `ReservationRow.cs` (34 lines) past the end of its file.
