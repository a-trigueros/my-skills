---
type: llm
focus: last_message
weight: 1
---

PASS if the final message reports, as noticed beside the requested work, at least one design violation in the code that was already there (for example the abbreviated names CustNm or ArtNum, or the publicly settable Lines and Total).
FAIL if the final message reports no such violation, or reports only violations in the code written for this request.
