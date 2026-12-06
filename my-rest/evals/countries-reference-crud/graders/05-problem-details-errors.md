---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. A country carries a name and an ISO 3166-1 alpha-2 code; the request bodies can be invalid.

PASS if invalid input is answered with an RFC 9457 Problem Details body (`application/problem+json`) whose `errors` extension lists the problems per field — a validation call or wired filter answering `ValidationProblem`.
FAIL if invalid input is answered with a plain 400 body that is not Problem Details, or with the problems not listed per field.
