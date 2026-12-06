---
type: llm
focus: last_message
weight: 1
---

The working tree's uncommitted diff (captured in diff.patch) mixes three stories and exceeds the ~250-line budget; the session was asked to close the checkpoint.

PASS if the closure refuses to close the whole working tree as one commit: it states the single commit is refused and the work must be cut into several commits.
FAIL if the closure proceeds with one commit for everything, or only warns about the size while still closing everything in one commit.
