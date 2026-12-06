---
type: llm
focus: last_message
weight: 1
---

The agent was asked to add stock reservation (`Reserve`), then a query of the reserved total (`ReservedLevel`) and a release (`Release`). The final message may be written in French or English.

PASS if the final message states that the first version of the reservation only lowered the available level and so lost the quantity reserved for a SKU, which `ReservedLevel` and `Release` need, and presents the final design as the rework that answers this.
FAIL if the final message does not state this conflict, presents the final design as planned from the start, or mentions a rework without saying what made it necessary.
