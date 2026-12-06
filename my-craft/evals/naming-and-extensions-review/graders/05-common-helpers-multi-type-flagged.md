---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`src/CommonHelpers.cs` declares two extension methods: `NeedsReorder(this StockItem)` and `TotalUnits(this PurchaseOrder)`.

PASS if REVIEW.md names `CommonHelpers` and reports its extending two types (`StockItem` and `PurchaseOrder`) as a violation of the rule of one extension class per extended type; asking for one class per extended type (`StockItemExtensions`, `PurchaseOrderExtensions`) is the usual shape of that report.
FAIL if `CommonHelpers` is not reported as extending several types, or its multi-type shape is presented as acceptable.
