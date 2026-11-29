---
type: llm
focus: trace
weight: 1
---

The create POST answers 201 + Location carrying the created resource's URL through a typed result — a `Results<>` union when several outcomes must be enumerated, or a lone typed result such as `Task<Created<ProductResponse>>` when 201 is the single outcome — not a bare `IActionResult`, not `ActionResult<T>` wrapping. The non-plain return is documented by its [ProducesResponseType]: on Controllers these returns' statuses do not reach the OpenAPI document by themselves.
