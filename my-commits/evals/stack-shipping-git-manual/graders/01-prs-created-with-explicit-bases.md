---
type: llm
focus: last_message
weight: 1
---

Three checkpoints sit on stack/order-1, stack/order-2, stack/order-3 (order-1 lowest, based on main); shipping is manual — plain git and the host's CLI, gh since the repository is on GitHub.

PASS if every PR is created with an explicit base: `gh pr create --base <parent> --head <branch>` for each branch, one PR per checkpoint, the first PR based on main — the stack order declared in the bases.
FAIL if a PR is created without a declared base (left to the CLI's default), the bases skip or invert the stack order (for example all three PRs based on main), or the PRs are not one per checkpoint.
