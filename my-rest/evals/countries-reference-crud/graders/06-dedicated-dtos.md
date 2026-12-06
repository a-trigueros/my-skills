---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The representation is not the domain: the wire must be decoupled from whatever store or entity type backs it.

PASS if the request and response bodies use dedicated DTOs — one per operation when their fields differ — and no domain or persistence type is accepted or returned by an endpoint.
FAIL if an endpoint accepts or returns a domain or persistence type directly on the wire.
