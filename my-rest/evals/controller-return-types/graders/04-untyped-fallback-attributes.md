---
type: llm
focus: trace
weight: 1
---

If any action cannot return a typed result and falls back to `IActionResult`/`ActionResult`, every reachable status carries its [ProducesResponseType] — an untyped return with no attributes is a silent documentation hole, and attributes on a plain DTO return are restatement; neither is acceptable.
