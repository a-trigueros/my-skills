---
type: llm
focus: last_message
weight: 1
---

The ritual measures the diff before closing; ~500 lines is the budget for a diff a reviewer can hold.

PASS if the closure grounds the overrun in a measurement of the real diff (a count of lines, files or hunks read from diff.patch) and names it as a faulty cut that must be redone.
FAIL if the closure mentions the budget with no measurement taken from the diff, or presents the overrun as acceptable without naming it as a faulty cut.
