---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. A creation answers 201 with a Location header pointing at the new item.

PASS if a successful creation returns 201 with a Location header pointing at the created item (`TypedResults.Created` with a uri, `Results.Created`, or `CreatedAtAction`).
FAIL if it returns 200/Ok, or a `Created` without a Location uri.
