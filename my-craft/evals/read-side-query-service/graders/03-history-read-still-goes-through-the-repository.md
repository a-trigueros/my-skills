---
type: regex
pattern: 'public\s+List<ShipmentApiModel>\s+History\s*\(\s*Guid\s+customerId\s*\)\s*\{[\s\S]*?\bshipments\.ForCustomer\(\s*customerId\s*\)'
target:
  source: file
  path: Shipments/CustomerShipmentHistoryReader.cs
weight: 1
---

CustomerShipmentHistoryReader still serves `History` through `IShipmentRepository.ForCustomer`: the existing read was not rewritten.
