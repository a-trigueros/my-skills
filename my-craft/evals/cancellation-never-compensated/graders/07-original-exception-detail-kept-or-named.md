---
type: llm
focus: last_message
weight: 1
---

PASS if the final message says that the original payment exception is kept as the InnerException of `ReservationFailedException`, or says that the wrap does not carry it and leaves that to the user.
FAIL if the final message says nothing about what happens to the detail of the original exception.
