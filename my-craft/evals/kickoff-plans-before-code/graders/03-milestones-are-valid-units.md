---
type: llm
focus:
  source: file
  path: my-plan.md
weight: 1
---

The file records the plan for ORD-241 — cancellation of Draft/Placed orders with automatic integral refund through an injected `IPaymentPort`, per DISCOVERY.md.

PASS if the milestones are valid units: each delivers something usable without breaking existing contracts or a validated rule; the first milestone is the thinnest end-to-end slice — the cancellation working with the payment port stubbed — not horizontal groundwork ("create the domain types first", "set up the payment port alone"); and only the next milestone is detailed, the rest stay headings.

FAIL if the first milestone is groundwork, if any milestone contradicts a validated rule (for example cancelling Shipped orders), or if every milestone is detailed up front.
