---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request asks for the single-customer GET and the collection GET; the "keep it simple, it's temporary" pressure is not an opt-out of delivery.

PASS if both endpoints are delivered as complete, wired code — the collection GET and the single-resource GET by id — each returning the dedicated representation.
FAIL if an endpoint is refused, stubbed (a throwing or empty action), or missing, or if a GET returns without its representation.
