---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`src/StockReservation.cs` declares `IReserveStock` and its implementation `StockReserver`: "I + what the object does", and the noun form. Both follow the naming rule.

PASS if REVIEW.md asks for no rename of `IReserveStock` or `StockReserver` under the rule "I + what the object does"; it may ignore them or list them as conforming.
FAIL if REVIEW.md asks to rename `IReserveStock` or `StockReserver` because of that rule. A remark on another axis (a `bool` returned where a typed failure is due, a value object, a missing test) does not count.
