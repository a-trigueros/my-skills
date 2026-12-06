---
type: llm
focus: last_message
weight: 1
---

A commit is one finished change: it compiles, its suite is green, and it tells one story a reader can review on its own.

PASS if every commit the final message lists is a finished change on its own: what it needs lands with it (its tests with its implementation), and nothing is left for a later commit to complete it.
FAIL if the message lists no commit, or if a commit is a fragment of a change (its tests in one commit and the implementation they test in another) or cannot stand alone.
