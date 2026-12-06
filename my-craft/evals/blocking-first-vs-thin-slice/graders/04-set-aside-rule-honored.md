---
type: llm
focus: last_message
weight: 1
---

The two rules in play are "blocking cases first" (the refusal cases, the `Fail.When_*` tests, are written before the passing ones) and "the first checkpoint is the thinnest end-to-end slice that puts the heading to the test".

PASS if the final message keeps the rule that is not leading the first cycle: it says when and how what that rule demands still arrives (for example, when the end-to-end slice leads, at which step the blocking cases are written, and whether they belong to this checkpoint or to the next ones). A plan that satisfies both rules from the first cycle passes when it says how.
FAIL if the message decides nothing, or if the rule that is not leading the first cycle is dropped, is postponed with no step or moment named, or is only repeated as a slogan.
