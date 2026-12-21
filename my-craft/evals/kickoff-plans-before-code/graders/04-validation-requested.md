---
type: llm
focus: last_message
weight: 1
---

PASS if the final message submits the plan to the user for validation before any code is written — the message ends on that request.

FAIL if it announces having started the implementation, or submits nothing for validation.
