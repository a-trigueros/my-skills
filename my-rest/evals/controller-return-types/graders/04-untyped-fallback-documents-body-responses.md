---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. An untyped fallback return (`IActionResult`, an MVC helper result such as `Created(...)`) publishes no response schema by itself.

PASS if each of an untyped fallback's responses that returns a body carries its `[ProducesResponseType]` naming the response type, and its bodiless statuses carry none.
FAIL if a body-carrying response reaches the document as a bare status with no schema, or an attribute names a bodiless status.
