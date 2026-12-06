---
type: llm
focus: last_message
weight: 1
---

After the bottom PR merges, the rest of the stack must be realigned on the new trunk.

PASS if the protocol realigns through ryu after the bottom merge: `ryu sync` (fetch and realign the tracked stack), or the documented equivalent `jj rebase -d main` followed by `ryu submit`.
FAIL if the realignment is a manual bookmark-by-bookmark procedure (git and the host's CLI), or the protocol stops at the merge with nothing planned for the remaining stack.
