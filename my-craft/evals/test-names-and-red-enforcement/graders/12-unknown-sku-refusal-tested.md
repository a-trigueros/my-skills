---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line. `Stock.Available` answers 0 for a SKU the stock does not know.
PASS if a dedicated test reserves a SKU the stock does not know and asserts that the reservation is refused.
FAIL if no test both reserves an unknown SKU and asserts its refusal (a test that only checks the level 0 does not count), or if the unknown-SKU case is only implied by the data of a test about something else.
