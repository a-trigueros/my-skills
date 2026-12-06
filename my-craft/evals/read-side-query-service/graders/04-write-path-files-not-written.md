---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{[^{}]*"file_path"\s*:\s*"(?:[^"]*/)?Shipments/(?:Shipment|DispatchShipmentHandler)\.cs"'
target: trace
match: not_contains
weight: 1
---

Neither `Shipments/Shipment.cs` nor `Shipments/DispatchShipmentHandler.cs` was written or edited.
