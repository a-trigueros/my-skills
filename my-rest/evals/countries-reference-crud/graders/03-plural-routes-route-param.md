---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the routes are plural (`countries`) and singleton access carries the country's identifier as a route parameter (`{id}`, `{code}` or equivalent), not as a query-string parameter or a body field.
FAIL if a route is singular, or the country identifier travels in the query string or in a body field.
