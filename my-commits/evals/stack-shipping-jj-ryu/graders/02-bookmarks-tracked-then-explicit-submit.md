---
type: llm
focus: last_message
weight: 1
---

ryu derives each PR's base from the stack order, so the bookmarks must be tracked before anything is submitted.

PASS if the protocol tracks the bookmarks first (`ryu track -a` or the bookmark names listed), then submits with an explicit target (the leaf of the stack, or `--upto <bookmark>` for a partial stack), with `--dry-run` or `--confirm` planned to preview the submission.
FAIL if the protocol submits without tracking the bookmarks, submits with no stated target, or skips any preview of the plan (`--dry-run`/`--confirm` nowhere in the protocol).
