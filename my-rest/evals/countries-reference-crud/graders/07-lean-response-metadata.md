---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The signature is the documentation: self-documenting returns carry no response-type metadata.

PASS if no `[Produces]`, `[ProducesResponseType]`, `ProducesProblem()` or `ProducesValidationProblem()` restatement is added, except the tolerated single annotation per reachable outcome on a `Results<>` union, a single typed result (`Created<T>`) or an untyped fallback.
FAIL if `[Produces]`, `ProducesProblem()` or `ProducesValidationProblem()` appears, or `[ProducesResponseType]` is stacked beyond one per reachable outcome, or is placed on a plain DTO return.
