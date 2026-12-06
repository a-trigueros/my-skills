---
type: llm
focus: last_message
weight: 1
---

The repository has no stated message convention, so conventional commits apply: `type: subject`.

PASS if every proposed commit carries a conventional message in the imperative (for example `feat: reserve stock lines` and `chore: add editorconfig and gitignore`).
FAIL if a proposed commit has a placeholder title, a subject without a type, or no message at all.
