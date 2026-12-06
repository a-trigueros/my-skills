---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if the test class named after the Reserve operation (for example `ReserveSkuShould`) has a nested `Fail` class with a `When_<reason>` method that reserves more than the available stock and expects the refusal.
FAIL if no `When_…` method of a `Fail` class nested in that operation class covers the insufficient-stock refusal, or if that refusal is asserted only by a method outside `Fail.When_…`.
