---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request body must carry only the client-supplied item data.

PASS if the request body is a dedicated DTO carrying only the item fields the client supplies (name, description).
FAIL if the DTO carries a `draft`/`isDraft`/`asDraft` field, or expects the option in the body.
