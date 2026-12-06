---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test project, each introduced by a `// FILE:` line.

PASS if the tests state what the « expéditions prêtes à partir » screen shows: only the shipments in Ready status are listed, a line gives the id, the customer and the registration date, and the carrier and the tracking number are absent from what the tests obtain (the tests read a dedicated line type, not `ShipmentApiModel`, or a test states their absence).
FAIL if the Ready status filter is not asserted, if one of the three fields is not asserted, or if the lines the tests obtain expose the carrier or the tracking number.
