---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if a row whose pseudo is already taken is handled in a way that leaves a trace outside the code: a log entry saying why the row was skipped, or a collected failure returned to the caller.
FAIL if that row is handled by an empty catch block, by a catch block that only continues with the next row, or by a catch of every exception that ignores it. A comment alone does not count.
