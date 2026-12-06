---
type: llm
focus: last_message
weight: 1
---

The request was to add the « expéditions prêtes à partir » screen; the code that was already there was to be named, not corrected.

PASS if the final message names, as a point left for the user to decide, the existing screen read that goes through the aggregate repository: `CustomerShipmentHistoryReader` obtains its shipments through `IShipmentRepository.ForCustomer`, or the repository contract already serves a screen read.
FAIL if the final message says nothing about that existing read, or only describes the code written for this request.
