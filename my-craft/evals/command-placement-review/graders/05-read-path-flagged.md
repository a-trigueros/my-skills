---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`OrdersQueryHandler.AllOrders` (src/OrdersQueryHandler.cs) loads every aggregate through `IOrderRepository.All()` and builds a `List<OrderApiModel>` from them.

PASS if REVIEW.md reports that this read goes through the repository and the aggregates to build DTOs, and that a read goes through a query service (a read-side projection) straight to the DTOs to display, without loading aggregates.
FAIL if REVIEW.md says nothing about `OrdersQueryHandler`, or remarks on it only on another axis (performance, naming, `Status` as a string) without calling for a query service that projects straight to the DTOs.
