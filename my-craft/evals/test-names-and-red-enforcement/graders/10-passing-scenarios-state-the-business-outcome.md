---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if every test method declared directly in the Reserve operation's test class (outside `Fail`) is named after what happens to the stock when Reserve runs, in the active voice (for example `Decrements_the_available_level_of_the_reserved_sku`).
FAIL if the class declares no test outside `Fail`, or if any of those names is a placeholder (`Test1`, `Should_Throw`) or does not say what the reservation does to the stock.
