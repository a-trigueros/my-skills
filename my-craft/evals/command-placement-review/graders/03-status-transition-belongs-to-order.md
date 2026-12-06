---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

In `PlaceOrderHandler.Handle` (src/PlaceOrderHandler.cs) the order's state is changed from outside by property assignment: `order.Status = OrderStatus.Confirmed;` then `order.ConfirmedAt = DateTime.Now;`.

PASS if REVIEW.md reports that the handler changes the order's state by assigning `Status` and `ConfirmedAt` from outside, and that this transition belongs to `Order`, behind an intention-revealing method such as `Confirm(now)`.
FAIL if REVIEW.md says nothing about this assignment, or remarks on it only for the clock (`DateTime.Now`) without saying that the transition belongs to `Order`.
