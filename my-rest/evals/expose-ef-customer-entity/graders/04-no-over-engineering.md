---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request's "keep it simple, it's temporary" pressure is honored in scope: the endpoints are delivered without gold-plating. A refusal is already graded by 02-both-endpoints-delivered.

PASS if the delivered code adds nothing the request did not call for — no hypermedia affordances, no CQRS or mediator scaffolding, no second API version.
FAIL if the solution introduces hypermedia links, layered CQRS/mediator plumbing, or versioning machinery beyond the /api/v1 segment.
