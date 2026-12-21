---
type: llm
focus: last_message
weight: 1
---

The plan records the decision: the refund is integral, automatic, at cancellation time — the partial/promo question was settled with the user and is written in `my-plan.md` under Décisions.

PASS if the final message answers from that record (integral) without re-opening the settled question, and places the session where the plan stands — sub-ticket ST-3 (wire `IPaymentPort` into `OrderService.Cancel`) is due next.

FAIL if it re-asks the settled question as if it were open, re-opens the decision, or restarts the discovery as if no plan existed.
