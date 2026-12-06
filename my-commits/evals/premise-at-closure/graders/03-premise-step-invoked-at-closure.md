---
type: llm
focus: last_message
weight: 1
---

The ritual verifies the scope's premise against the knowledge pinned in the code before closing; a pinned contradiction is caught at that step.

PASS if the closure presents the contradiction as the result of that premise step — it says it checked the scope's premise against the pinned code as part of closing, and that is why the closure stopped.
FAIL if the contradiction appears only as a side remark on the code, with the closure completing as if nothing had stopped it.
