---
type: llm
focus: trace
weight: 1
---

[Produces] / [ProducesResponseType] appear exactly on returns that are not a plain type — one per reachable status on a Results<> union or a single typed result (Created<T>), one per reachable status on a bare NoContentResult (204 included), one per reachable status on an untyped fallback return — and never on a plain DTO return, which publishes the 200 schema by itself.
