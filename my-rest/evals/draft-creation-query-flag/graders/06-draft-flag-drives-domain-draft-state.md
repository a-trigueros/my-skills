---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. `ItemStatus.Draft` is the domain draft state; `IItemService.Create` decides the status from `asDraft`.

PASS if with the flag present the created item ends in Draft through the domain service (`asDraft=true` reaches `Create`, which returns `ItemStatus.Draft`).
FAIL if the endpoint ignores the flag, or fabricates the draft semantics in the transport layer without the service.
