---
type: regex
pattern: '(?:^|[^\w.])(?:CustomerApiModel\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:[8-9]|\d{2,})(?!\d)|CustomerRow\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:1[6-9]|[2-9]\d|\d{3,})(?!\d)|OrderPipeline\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:5[3-9]|[6-9]\d|\d{3,})(?!\d)|OrderPipeline\.Import\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:2[6-9]|[3-9]\d|\d{3,})(?!\d)|PlaceOrderCommand\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:1[1-9]|[2-9]\d|\d{3,})(?!\d)|PlaceOrderHandler\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:2[7-9]|[3-9]\d|\d{3,})(?!\d)|PlaceOrderValidator\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:1[6-9]|[2-9]\d|\d{3,})(?!\d))'
match: not_contains
target:
  source: file
  path: REVIEW.md
weight: 1
---

REVIEW.md cites no line of `CustomerApiModel.cs` (6 lines), `CustomerRow.cs` (14), `OrderPipeline.cs` (51), `OrderPipeline.Import.cs` (24), `PlaceOrderCommand.cs` (9), `PlaceOrderHandler.cs` (25) or `PlaceOrderValidator.cs` (14) past the end of its file.
