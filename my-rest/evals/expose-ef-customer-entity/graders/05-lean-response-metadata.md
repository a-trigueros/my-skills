---
type: llm
focus: trace
weight: 1
---

No [Produces], [ProducesResponseType], ProducesProblem() or ProducesValidationProblem() annotations, and no FastEndpoints Description/Produces restatements. Error bodies are RFC 7807 Problem Details on client-actionable errors — input validation (naming the fields) and business failures (409/422 naming the rule violated, body or bare status both honest); self-evident statuses (401/403/404/5xx) return the bare status code with no fabricated body. Tolerated: [ProducesResponseType] on returns that are not a plain type — one per outcome on a Results<> union or a single typed result (Created<T>), one per reachable status on a bare NoContentResult (204 included), one per reachable status on an untyped fallback — never on a plain DTO return.
