---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the route is plural (`users`) and the user identifier travels as a route parameter (`{userId}` or equivalent), not as a query-string parameter or a body field.
FAIL if a route is singular, or the identifier is read from the query string or a body field.
