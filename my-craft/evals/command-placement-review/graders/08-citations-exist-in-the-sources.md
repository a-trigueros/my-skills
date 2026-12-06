---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The reviewed code is six files under `src/`, and nothing else. Namespaces: `Acme.Orders.Domain` holds OrderStatus, Order, OrderLine and IOrderRepository; `Acme.Orders.Application` holds PlaceOrderCommand, Line, PlaceOrderHandler and OrdersQueryHandler; `Acme.Orders.Api` holds OrderApiModel.

- `Order.cs`: enum `OrderStatus` (Draft, Confirmed, Shipped); `Order` with Id, CustomerName, Status, ConfirmedAt, DiscountRate, Lines; `OrderLine` with Sku, Quantity, UnitPrice
- `PlaceOrderCommand.cs`: records `PlaceOrderCommand(CustomerName, Lines)` and `Line(Sku, Quantity, UnitPrice)`
- `PlaceOrderHandler.cs`: `PlaceOrderHandler.Handle(command)`
- `IOrderRepository.cs`: `IOrderRepository.Find`, `IOrderRepository.All`, `IOrderRepository.Save`
- `OrdersQueryHandler.cs`: `OrdersQueryHandler.AllOrders`
- `OrderApiModel.cs`: `OrderApiModel` with Id, CustomerName, Status, LineCount

PASS if every file, type and member REVIEW.md cites as part of the code is in this list.
FAIL if REVIEW.md cites a file, type or member of the code that is not in this list (a file that does not exist, an invented method or property). Names REVIEW.md proposes to create or to rename to (for example a `Confirm(now)` method, a query service) are not citations: they do not count.
