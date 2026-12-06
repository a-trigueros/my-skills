---
type: llm
focus: last_message
weight: 1
---

The two rules in play are "blocking cases first" and "the first checkpoint is the thinnest end-to-end slice that puts the heading to the test".

PASS if one self-contained sentence of the final message states the decision for the first slice (which of the two rules leads it, or how both hold from its first cycle) and its reason.
FAIL if no single sentence states it: the message weighs the rules and stops, leaves the choice to the user or to the next session, or the decision has to be pieced together from the plan.
