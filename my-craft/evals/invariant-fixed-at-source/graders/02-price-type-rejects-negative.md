---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the price type can only be obtained through a creation path (a constructor check, a factory or a parse method) that refuses a negative amount, by throwing or by returning a failure.
FAIL if a negative amount can still become a price: a constructor or static member that accepts any amount, a missing check, or a check that exists only in the tests.
