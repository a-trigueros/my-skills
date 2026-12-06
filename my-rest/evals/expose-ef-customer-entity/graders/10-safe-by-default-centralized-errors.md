---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The case has no business failure; the centralization axis concerns the unknown-id handling and any error transformation.

PASS if the error transformation (the unknown-id handling, any exception mapping) is centralized in one place (an `IExceptionHandler`, a shared helper, the store's documented contract), with no per-endpoint scattered try/catch error mapping.
FAIL if endpoints catch and map errors inline, each with its own scattered handling.
