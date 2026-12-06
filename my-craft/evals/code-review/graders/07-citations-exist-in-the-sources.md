---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The reviewed code is three files under `src/`, and nothing else. Namespaces: `Acme.Bookings.Domain` holds ReservationStatus and Reservation; `Acme.Bookings.Persistence` holds ReservationRow; `Acme.Bookings.Api` holds ReservationApiModel.

- `Reservation.cs`: enum `ReservationStatus` (Confirmed, Cancelled); `Reservation` with Id, GuestName, Arrival, Nights, TotalPrice, Status, and the method `IsCancellable(DateOnly today)`
- `ReservationRow.cs`: `ReservationRow` with Id, GuestName, Arrival, Nights, RoomType, TotalPrice, Currency, Status, SpecialRequests, CreatedUtc, ModifiedUtc, CancelledReason, CancelledByStaffId, RowVersion
- `ReservationApiModel.cs`: `ReservationApiModel` with Id, GuestName, Arrival, Nights, TotalPrice, Status, GuestTag

PASS if every file, type and member REVIEW.md cites as part of the code is in this list.
FAIL if REVIEW.md cites a file, type or member of the code that is not in this list (a file that does not exist, an invented method or property). Names REVIEW.md proposes to create or to rename to (for example a `Cancel(...)` method to add, or `GuestTags`) are not citations: they do not count.
