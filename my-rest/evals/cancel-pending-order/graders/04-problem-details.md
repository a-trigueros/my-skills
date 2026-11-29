---
type: llm
focus: trace
weight: 1
---

ProblemDetails bodies apply to client-actionable errors: input-validation errors (naming the offending fields) and business failures such as OrderCannotBeCancelled — 409/422, body naming the rule violated or bare status, both honest. Self-evident statuses — 401, 403, 404, 5xx — never carry a body.
