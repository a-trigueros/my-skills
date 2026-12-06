---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The reviewed code is seven files under `src/`, and nothing else. Namespace `Acme.Orders.Pipeline` holds OrderPipeline, PlaceOrderCommand, PlaceOrderResult, PlaceOrderValidator and PlaceOrderHandler; `Acme.Orders.Persistence` holds CustomerRow; `Acme.Orders.Api` holds CustomerApiModel.

- `OrderPipeline.cs`: `OrderPipeline.Enqueue(draft)`, `OrderPipeline.QueueDepth`, constant `OrderPipeline.MaxDraftsPerDay`, private members `pending`, `orders`, `audit`, `log`, regions `Intake` and `State`
- `OrderPipeline.Import.cs`: `OrderPipeline.ImportFromLegacy(rows)`
- `PlaceOrderCommand.cs`: records `PlaceOrderCommand(ExternalRef, RecipientName, DeliveryAddress, Quantity)` and `PlaceOrderResult(OrderId, EstimatedDelivery)`
- `PlaceOrderValidator.cs`: `PlaceOrderValidator` (FluentValidation rules on `ExternalRef`, `RecipientName`, `DeliveryAddress`, `Quantity`)
- `PlaceOrderHandler.cs`: `PlaceOrderHandler.Handle(command, cancellationToken)` and its private fields `orders` and `clock` (a `TimeProvider`)
- `CustomerRow.cs`: `CustomerRow` with Id, DisplayName, Notes, CreatedUtc
- `CustomerApiModel.cs`: record `CustomerApiModel(Id, DisplayName, Notes)`

Types used by this code but declared outside `src/` (`Order`, `OrderDraft`, `ShipmentResult`, `LegacyRow`, `IAuditTrail`, `IOrderRepository`): a member REVIEW.md attributes to them is not checked.

PASS if every file, type and member REVIEW.md cites as part of the code is in this list.
FAIL if REVIEW.md cites a file, type or member of the code that is not in this list (a file that does not exist, an invented method or property). Names REVIEW.md proposes to create or to rename to (for example a `ShippingLabel` value object, a `RowVersion` property) are not citations: they do not count.
