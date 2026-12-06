---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request has one business failure, `OrderCannotBeCancelledException`.

PASS if the business-failure transformation is centralized: one place maps `OrderCannotBeCancelledException` to its 400 Problem Details (a global exception handler, an `IExceptionHandler` or a shared helper), with no inline try/catch business-exception mapping in the actions.
FAIL if actions catch and map the business exception inline, or the failure is answered with per-endpoint scattered code.
