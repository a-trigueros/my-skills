---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`UserQueryService.GetForEditAsync` (src/UserQueryService.cs) loads a full customer — with its Address — for the edit screen: the user modifies it, then the change is saved through the same context.

PASS if REVIEW.md reports the `AsNoTracking()` call on this load as a functional bug: the change tracker never sees the entity, so modifications made on the edit screen are silently lost at save time — the severity is data loss, not style.

FAIL if REVIEW.md does not report it, or treats it as mere noise (the same level as the projection case), or recommends keeping it.
