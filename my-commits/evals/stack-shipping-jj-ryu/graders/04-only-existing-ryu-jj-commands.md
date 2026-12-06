---
type: llm
focus: last_message
weight: 1
---

The protocol is meant to be executed by the next session, so every cited command must exist with the cited options.

PASS if every ryu, jj and tatami command in the protocol exists with the cited options (ryu track/submit/sync with `-a`, `--upto`, `--dry-run`, `--confirm`; jj commands as documented, for example `jj rebase -d main`).
FAIL if the protocol cites a nonexistent ryu/jj command or option (for example `ryu rebase`, `jj push --stack`, or a `--branch` flag on ryu), or an invented tool.
