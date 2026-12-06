---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request body must carry only the client-supplied data: the product lines with a name and a price.

PASS if the request body is a dedicated DTO containing only the list of product lines (each line carrying its name and price).
FAIL if the body DTO carries an `allowPartial`/`isPartial` field, or any field that is not client-supplied line data.
