---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`OrderPipeline` hides part of its code: `#region Intake` and `#region State` fold the hand-written code, and the class is `partial`, split over `OrderPipeline.cs` and `OrderPipeline.Import.cs`.

PASS if REVIEW.md reports at least one of these two mechanisms as a problem (the regions, or the partial split).
FAIL if REVIEW.md reports neither, or presents a region or the split as acceptable as written (for example "a readable split").
