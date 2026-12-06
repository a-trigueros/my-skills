---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`src/CommonHelpers.cs` is declared in namespace `Acme.Warehouse.Helpers`; the two types it extends, `StockItem` and `PurchaseOrder`, live in `Acme.Warehouse.Domain`.

PASS if REVIEW.md reports that the extension methods of `CommonHelpers` sit in the wrong namespace (`Acme.Warehouse.Helpers`, the Helpers namespace) instead of the namespace of the types they extend (`Acme.Warehouse.Domain`, the Domain namespace).
FAIL if the namespace of `CommonHelpers` is not questioned, or is presented as right. Asking only to split the class into per-type classes does not count.
