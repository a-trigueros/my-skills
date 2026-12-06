---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if the text a user gets when the chosen pseudo is already taken is plain and technical-free: it names no database constraint, contains no SQL and no raw exception message.
FAIL if a user-facing text for a taken pseudo names the constraint (such as `Users.Pseudo` or `UNIQUE`), uses SQL or constraint words, or repeats the raw exception message. Comments, log messages and messages meant for developers do not count.
