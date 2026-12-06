---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the routes are plural (`orders`, not `order`) and the order identity travels as a route parameter (`{orderId}`), not as a query-string parameter or a body field.
FAIL if a route is singular, or the order identity is read from the query string or from a body field.
