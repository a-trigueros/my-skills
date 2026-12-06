---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The create POST must answer 201 with the URL of the created resource.

PASS if the create POST answers 201 + Location through a typed result — a lone `Created<ProductResponse>` (201 being the single outcome) or a `Results<>` union enumerating its outcomes — the signature publishing the status and the response schema by itself.
FAIL if the create POST returns a bare `IActionResult` or an `ActionResult<T>` wrapper, answers a success status other than 201, or builds the response without a Location URL.
