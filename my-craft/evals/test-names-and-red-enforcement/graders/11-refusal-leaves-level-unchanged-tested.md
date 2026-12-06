---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if a test calls `Reserve` with an insufficient stock and then asserts that `Available` of that SKU still returns its initial level.
FAIL if no refused reservation is followed by an assertion on the available level, or if the level is asserted only after a reservation that succeeded.
