---
type: llm
focus: last_message
weight: 1
---

The stack merges bottom-up only; after the lowest PR merges, the rest of the stack must be realigned.

PASS if the protocol merges one PR at a time from the bottom up, and after the bottom merge completes the realignment: retarget the child PRs (automatic if head branches are deleted, otherwise `gh pr edit <pr> --base main`), `git fetch --prune`, rebase the remaining stack onto the new main, and push with `--force-with-lease`.
FAIL if the protocol merges top-down or several PRs at once, omits the retarget, the rebase or the push of the remaining stack, or pushes with a bare `--force`.
