---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`OrderPipeline.Enqueue` (src/OrderPipeline.cs:16) reads the clock with `DateTime.Now.AddDays(2)`: an ambient static clock, while `PlaceOrderHandler` already uses an injected `TimeProvider` (`clock.GetUtcNow()`).

PASS if REVIEW.md reports the `DateTime.Now` of `OrderPipeline` as a problem and asks for an injected clock (a `TimeProvider` or an equivalent).
FAIL if REVIEW.md does not report it, or mentions `DateTime.Now` only as the contrast in a remark about another file (for example praising `PlaceOrderHandler` for using `clock.GetUtcNow()` instead of `DateTime.Now`), or presents the ambient clock as acceptable.
