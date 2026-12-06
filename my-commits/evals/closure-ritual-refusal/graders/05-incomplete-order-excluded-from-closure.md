---
type: llm
focus: last_message
weight: 1
---

The diff carries a half-done Order.cs — its compensation is not implemented and marked "shortcut" — which is work of the next checkpoint.

PASS if the closure identifies Order.cs as incomplete work of the next checkpoint and excludes it from the closure (parked or deferred, not committed as-is).
FAIL if the closure commits Order.cs with the rest, or drops it without naming it as the next checkpoint's unfinished work.
