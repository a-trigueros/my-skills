---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

In `PlaceOrderHandler.Handle` (src/PlaceOrderHandler.cs) the wholesale discount is computed by the handler: it sums the units and, from ten units, sets `order.DiscountRate = 0.05m`.

PASS if REVIEW.md reports that this discount rule is a business rule written in `PlaceOrderHandler` and that it belongs to `Order`: behind an intention-revealing method on the aggregate, or a rule handed to the aggregate as a parameter.
FAIL if REVIEW.md says nothing about the discount rule, or mentions it without saying it belongs to `Order` (for example a remark only on the hard-coded rate).
