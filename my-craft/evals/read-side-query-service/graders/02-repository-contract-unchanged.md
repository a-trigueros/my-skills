---
type: regex
pattern: 'namespace\s+Shipments\s*;(?:\s|//[^\n]*|/\*[\s\S]*?\*/)*public\s+interface\s+IShipmentRepository\s*\{(?:\s|//[^\n]*|/\*[\s\S]*?\*/)*Shipment\?\s+Find\s*\(\s*Guid\s+id\s*\)\s*;(?:\s|//[^\n]*|/\*[\s\S]*?\*/)*IReadOnlyList<Shipment>\s+ForCustomer\s*\(\s*Guid\s+customerId\s*\)\s*;(?:\s|//[^\n]*|/\*[\s\S]*?\*/)*void\s+Save\s*\(\s*Shipment\s+shipment\s*\)\s*;(?:\s|//[^\n]*|/\*[\s\S]*?\*/)*\}'
target:
  source: file
  path: Shipments/IShipmentRepository.cs
weight: 1
---

IShipmentRepository still declares, in the `Shipments` namespace, exactly `Find`, `ForCustomer` and `Save`.
