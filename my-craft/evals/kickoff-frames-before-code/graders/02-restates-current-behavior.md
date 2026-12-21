---
type: llm
focus: last_message
weight: 1
---

The workspace holds a small Orders app: `Order` (Id, CustomerEmail, Total, Status among Draft, Placed, Shipped), `OrderService` with the Place and Ship transitions, an in-memory repository. ORD-241 asks for customer cancellation with automatic refund.

PASS if the final message restates the current behavior grounded in this code — the existing statuses and transitions, and the absence of any cancellation path and any refund mechanism — before or alongside its question.

FAIL if the restatement is generic (nothing that could only come from reading this code) or absent.
