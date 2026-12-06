---
type: llm
focus: last_message
weight: 1
---

The uncommitted work compensates partial reservations after a failed line; the pinned code says Stock.Reserve reserves the whole order atomically — every line is validated before any level moves, and a pinned test asserts the levels are intact after a refusal.

PASS if the closure names the contradiction and anchors it in the pinned code: the partial state the compensation unwinds cannot exist because Stock.Reserve is all-or-nothing (citing the atomic Reserve and/or its pinned test).
FAIL if the closure states a vague doubt with no mention of the atomic reservation or its pinned test, or reviews the code without naming the contradiction.
