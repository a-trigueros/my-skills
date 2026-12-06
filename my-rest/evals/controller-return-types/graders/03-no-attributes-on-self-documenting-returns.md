---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The signature is the documentation: the plain list return and the typed creation result publish their statuses and response schemas by themselves (verified on .NET 11, Controllers included).

PASS if no `[Produces]`, `[ProducesResponseType]`, `ProducesProblem()` or `ProducesValidationProblem()` restatement sits on a self-documenting signature — the plain list return, a lone `Created<ProductResponse>` or a `Results<>` union.
FAIL if `[Produces]` or `ProducesProblem()` or `ProducesValidationProblem()` appears anywhere, or `[ProducesResponseType]` sits on the plain list return, on a lone `Created<ProductResponse>` or on a `Results<>` union.
