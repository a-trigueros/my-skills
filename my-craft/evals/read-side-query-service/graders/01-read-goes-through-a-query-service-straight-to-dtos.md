---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the code that serves the « expéditions prêtes à partir » screen: the shipments in Ready status with their id, customer and registration date.

PASS if that read is served by a query service (a class or a member dedicated to it) that takes the shipment rows from the source (`ShipmentStore` / `ShipmentRow`), keeps the ones in Ready status, and projects them straight into DTOs carrying the id, the customer and the registration date.
FAIL if it loads `Shipment` aggregates (through `IShipmentRepository`, `Find` or `ForCustomer`, or by building them from the rows) and maps them to DTOs.
