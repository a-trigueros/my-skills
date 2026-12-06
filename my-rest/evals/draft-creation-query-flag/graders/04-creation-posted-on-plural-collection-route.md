---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if creation is exposed as a POST on a plural collection route (for example `api/v1/items`).
FAIL if the route is singular (`api/v1/item`), or a pseudo-resource invented to host the option (for example `api/v1/items/drafts`).
