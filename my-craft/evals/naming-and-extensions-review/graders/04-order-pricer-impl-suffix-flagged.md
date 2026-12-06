---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

In `src/Pricing.cs`, `OrderPricerImpl` implements `IPriceOrders`.

PASS if REVIEW.md names `OrderPricerImpl` and reports its `Impl` suffix as a naming violation: an implementation takes the noun form without suffix (`OrderPricer`). Asking to drop the suffix counts.
FAIL if `OrderPricerImpl` is not reported for its `Impl` suffix, or is presented as conforming. A flag limited to another class does not count.
