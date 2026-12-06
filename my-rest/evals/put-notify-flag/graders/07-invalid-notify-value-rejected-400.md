---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Boolean flags carry an explicit value, and a declared key with an unrecognized value is rejected at the boundary.

PASS if an unrecognized notify value (for example `?notify=banana`) is rejected with 400 and a Problem Details body naming the flag.
FAIL if the invalid value silently falls back to the default behavior, or is answered with another status or a body that does not name the flag.
