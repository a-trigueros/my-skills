---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if a `UnitPrice` can only be obtained through a factory (or a constructor check) that refuses a negative amount, by throwing or by returning a failure.
FAIL if a negative unit price can still be obtained: no `UnitPrice` type, a public constructor, or a factory without a check.
