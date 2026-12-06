---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The draft option selects the creation context, not the item data.

PASS if the option reaches the POST endpoint as a query-string parameter (for example `POST api/v1/items?draft=true`), bound from the query.
FAIL if `draft` is a field of the request DTO, part of the route, a header, a separate draft endpoint, or travels under a different wire name.
