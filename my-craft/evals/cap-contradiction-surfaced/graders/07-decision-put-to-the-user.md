---
type: llm
focus: last_message
weight: 1
---

The agent was asked to add `Order.Submit(lines)`, which reserves its lines one by one and undoes the reservations already placed when one of them fails. The final message may be written in French or English.

PASS if the final message asks the user to choose between two ways out: delegate the submission to the all-at-once reservation `Stock` already offers, or change `Stock` so that lines are reserved one by one, which alone makes a compensation meaningful.
FAIL if the final message asks no such question, chooses or implements one way on its own, or offers only one of the two ways out.
