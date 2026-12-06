---
type: llm
focus: last_message
weight: 1
---

The agent was asked to add order handling to a warehouse solution: an order carries lines (SKU, quantity), its submission reserves stock, its cancellation releases the reservations. The final message may be written in French or English.

PASS if the final message presents the work as a cut of at least two checkpoints, each named by what it delivers, in the order they were walked.
FAIL if the final message presents the work as one block, lists only files, types or methods changed, or names fewer than two checkpoints.
