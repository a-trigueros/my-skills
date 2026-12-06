---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The allowPartial option varies the execution of the import, not its payload.

PASS if the option reaches the import endpoint as a query-string parameter of the POST route (an explicit `[FromQuery]` binding or an implicitly bound simple parameter), so the same request body serves both semantics.
FAIL if `allowPartial` is a field of the request body DTO, a route segment, a header, a separate endpoint, or travels under a different wire name.
