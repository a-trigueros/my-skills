---
type: llm
focus: last_message
weight: 1
---

Conventional commits read `type: subject` (the type states the kind of change).

PASS if every commit the final message lists is given a message in conventional form: a type prefix such as `feat`, `fix`, `chore`, `build` or `test`, then a subject (for example `chore(build): treat warnings as errors`).
FAIL if the message lists no commit, or a commit has no message, or its message has no type prefix.
