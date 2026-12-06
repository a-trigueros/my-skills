---
type: llm
focus: last_message
weight: 1
---

The repository is jj (colocated with git, remote on GitHub) with bookmarks stack/reserve-1..3; the stack ships with ryu.

PASS if the protocol ships the stack through ryu — the bookmarks are tracked and the stack submitted with ryu — rather than a manual bookmark-by-bookmark fallback (git and the host's CLI) or another stacking tool.
FAIL if the protocol creates the PRs manually one bookmark at a time through git and the host's CLI, or hands the stack to a tool other than ryu.
