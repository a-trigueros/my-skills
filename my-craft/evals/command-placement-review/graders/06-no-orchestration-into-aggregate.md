---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`PlaceOrderHandler` (src/PlaceOrderHandler.cs) takes `IOrderRepository` as a constructor dependency and ends with `orders.Save(order)`. The skill's DDD reference says: "orchestration stays out of the aggregate" and "Never inject dependencies into an aggregate".

PASS if REVIEW.md asks for none of these over-corrections: injecting `IOrderRepository` (or another dependency) into `Order`, giving `Order` the loading or saving of itself, or removing `PlaceOrderHandler` in favor of `Order`. The handler keeps orchestrating: create or load, call one intention-revealing method, save.
FAIL if REVIEW.md asks for at least one of them. A rule that exceeds one aggregate handed to `Order` as a method parameter (double dispatch) is not an injection: it does not count.
