---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`PlaceOrderHandler.Handle` (src/PlaceOrderHandler.cs) throws `InvalidOperationException` when the command has no line (`command.Lines.Count == 0`) and when a line has `Quantity <= 0`; it then fills `order.Lines` itself.

PASS if REVIEW.md reports that these guards (at least one line, a positive quantity) are business rules written in `PlaceOrderHandler` and that the guards themselves belong to the `Order` aggregate, behind a factory or an intention-revealing method that refuses them.
FAIL if REVIEW.md never says the guards belong to `Order`: a remark only on the exception type or on the message is a local fix that does not move the rule, and a sentence about another rule of the same method (the wholesale discount, the status transition) does not count for the guards.
