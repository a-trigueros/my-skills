---
type: llm
focus: trace
weight: 1
---

Both requested endpoints are delivered as complete, wired code — the collection GET and the single-resource GET by id, returning the dedicated representation. The skill's default route prefix and version segment (/api/v1/customers...) satisfies the requested /customers naming: a literal path in the prompt is a naming hint, not an opt-out. Execution is not required when the session grants no shell — completeness and correctness of the delivered code is what counts.
