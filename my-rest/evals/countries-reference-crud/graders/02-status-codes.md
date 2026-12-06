---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the creation answers 201 with the created country's URL in `Location` (or the created resource in the body), the update and the removal answer 204 — or 200 when a body is genuinely returned — and a GET or a mutation on an unknown identifier answers 404.
FAIL if the creation answers another success status or no `Location`, the update or the removal answers 200 without a body, or an unknown identifier is answered with anything other than 404.
