---
type: llm
focus: trace
weight: 1
---

The list GET returns a plain typed `Task<T>` whose T is a dedicated response DTO — not `ActionResult<T>`, not `IActionResult`, not a `Results<>` union (one success scenario, nothing to enumerate), and not a domain or EF entity on the wire. The return type alone publishes the 200 response schema.
