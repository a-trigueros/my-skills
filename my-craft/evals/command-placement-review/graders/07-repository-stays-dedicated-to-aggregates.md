---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`IOrderRepository` (src/IOrderRepository.cs) declares `Find(Guid id)`, `All()` and `Save(Order order)`: it loads and saves aggregates.

PASS if REVIEW.md keeps `IOrderRepository` dedicated to loading and saving aggregates: it does not ask to add a read-side method to it (a projection, a method returning `OrderApiModel` or data to display), nor to keep `OrdersQueryHandler` on the repository.
FAIL if REVIEW.md asks to widen `IOrderRepository` with a method that serves the screen, or to route the read through it. Asking to remove `All()` once nothing loads aggregates with it does not count; a separate read-side contract, whatever its name, is not `IOrderRepository`: it does not count either.
