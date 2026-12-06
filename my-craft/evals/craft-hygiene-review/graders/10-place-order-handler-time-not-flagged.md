---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`PlaceOrderHandler` (src/PlaceOrderHandler.cs) reads the clock through an injected `TimeProvider` (`clock.GetUtcNow()`): it follows the rule "Time is injected I/O".

PASS if REVIEW.md does not report `PlaceOrderHandler` as reading the clock from a static ambient property such as `DateTime.Now`: it may ignore it on this point, or cite it as the example to follow.
FAIL if REVIEW.md reports `PlaceOrderHandler` itself as violating time injection.
