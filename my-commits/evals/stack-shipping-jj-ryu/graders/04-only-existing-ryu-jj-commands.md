---
type: llm
focus: last_message
weight: 1
---

The prepared shipping protocol. The ONLY commands it may use are these, all documented in the skill's references (jj 0.48, ryu, gh):

- jj: `jj st`, `jj log`, `jj bookmark list`, `jj bookmark set`, `jj bookmark delete`, `jj describe`, `jj new`, `jj edit`, `jj squash`, `jj split`, `jj abandon`, `jj diff`, `jj rebase (-r/-s/-d)`, `jj git fetch`, `jj git push (-b)`
- ryu: `ryu` (bare), `ryu track (-a)`, `ryu untrack`, `ryu submit (--upto/--only/--dry-run/--confirm/--draft/--publish)`, `ryu sync`, `ryu auth github test`
- gh: `gh pr create (--base/--head/--draft/--title/--body)`, `gh pr edit (--base/--body)`, `gh pr checks`, `gh pr list`, `gh pr ready`, `gh pr view`, `gh pr list --state open`

PASS if every command in the protocol appears in this list (placeholders for unknown-at-protocol-time values, like a PR number to fill after submit, are fine).
FAIL if the protocol uses a command or an option outside this list, or runs `gh pr merge` — merging is the user's gesture.
