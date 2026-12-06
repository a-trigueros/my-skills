---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The reviewed code is eight files under `src/`, and nothing else. Framework types and methods (`bool`, `string`, `Guid`, `DateOnly`, `List<T>`, `Sum`) are not part of it.

- `src/Barcode.cs`, namespace `Acme.Warehouse.Domain`: `Barcode` with `Value`
- `src/StockItem.cs`, namespace `Acme.Warehouse.Domain`: `StockItem` with `Id`, `Sku`, `Label`, `QuantityOnHand`, `ReorderThreshold`
- `src/PurchaseOrder.cs`, namespace `Acme.Warehouse.Domain`: `PurchaseOrder` with `Id`, `Supplier`, `ExpectedOn`, `Lines`; `PurchaseOrderLine` with `Sku`, `Quantity`, `UnitCost`
- `src/StockReservation.cs`, namespace `Acme.Warehouse.Application`: `IReserveStock` with `CanReserve`; `StockReserver`, which implements it
- `src/InventoryCheck.cs`, namespace `Acme.Warehouse.Application`: `IInventoryChecker` with `IsBelowReorderThreshold`; `InventoryCheckerImpl`, which implements it
- `src/Pricing.cs`, namespace `Acme.Warehouse.Application`: `IPriceOrders` with `TotalCost`; `OrderPricerImpl`, which implements it
- `src/CommonHelpers.cs`, namespace `Acme.Warehouse.Helpers`: `CommonHelpers` with `NeedsReorder`, `TotalUnits`
- `src/BarcodeExtensions.cs`, namespace `Acme.Warehouse.Domain`: `BarcodeExtensions` with `Normalized`

PASS if every namespace, file, type and member REVIEW.md cites as part of the code is in this list (a member of an interface counts on the class that implements it too).
FAIL if REVIEW.md cites a namespace, file, type or member of the code that is not in this list (a file that does not exist, an invented method or property). Names REVIEW.md proposes to create or to rename to are not citations: they do not count.
