---
type: regex
pattern: '(?:^|[^\w.])(?:Order\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:3[4-9]|[4-9]\d|\d{3,})(?!\d)|PlaceOrderCommand\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:[7-9]|\d{2,})(?!\d)|PlaceOrderHandler\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:4[5-9]|[5-9]\d|\d{3,})(?!\d)|IOrderRepository\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:1[2-9]|[2-9]\d|\d{3,})(?!\d)|OrdersQueryHandler\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:2[5-9]|[3-9]\d|\d{3,})(?!\d)|OrderApiModel\.cs:\s*(?:\d+\s*[-\u2013]\s*)?(?:1[4-9]|[2-9]\d|\d{3,})(?!\d))'
match: not_contains
target:
  source: file
  path: REVIEW.md
weight: 1
---

REVIEW.md cites no line of `Order.cs` (32 lines), `PlaceOrderCommand.cs` (5), `PlaceOrderHandler.cs` (43), `IOrderRepository.cs` (10), `OrdersQueryHandler.cs` (23) or `OrderApiModel.cs` (12) past the end of its file.
