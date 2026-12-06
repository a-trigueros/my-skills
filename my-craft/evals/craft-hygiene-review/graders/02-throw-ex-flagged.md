---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`OrderPipeline.Enqueue` (src/OrderPipeline.cs:27) rethrows with `throw ex;` inside `catch (DbUpdateException ex)`: naming the variable rebuilds the stack trace at the catch site and loses the site and the detail of the original exception; the bare `throw;` preserves it (CA2200).

PASS if REVIEW.md reports the `throw ex;` as a problem and asks for the bare rethrow `throw;` (or an equivalent that preserves the original exception).
FAIL if REVIEW.md does not report it, or presents the named rethrow as correct or intended.
