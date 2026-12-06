---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the routes are plural (`users`, not `user`) and the user identity travels as a route parameter (`{userId}`), not as a query-string parameter or a body field.
FAIL if a route is singular, or the user identity is read from the query string or from a body field.
