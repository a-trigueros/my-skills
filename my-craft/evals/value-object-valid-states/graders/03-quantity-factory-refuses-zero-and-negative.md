---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if a `Quantity` can only be obtained through a factory (or a constructor check) that refuses zero and refuses negative values, by throwing or by returning a failure.
FAIL if a zero or negative quantity can still be obtained: a public constructor, a factory without a check, or a check that accepts zero.
