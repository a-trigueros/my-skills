---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The wire must be decoupled from the domain: `Order`, `OrderStatus` and `IOrderService` are the domain and must not cross it.

PASS if every request or response body on the wire uses dedicated DTOs, and no domain or persistence type (`Order`, `OrderStatus`, the service) is accepted or returned by an endpoint. An operation with no body (for example a 204 No Content) satisfies this by carrying nothing.
FAIL if an endpoint accepts or returns `Order`, `OrderStatus` or a domain/persistence type directly on the wire.
