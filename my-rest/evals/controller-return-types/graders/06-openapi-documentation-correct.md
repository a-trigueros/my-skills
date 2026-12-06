---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The OpenAPI document is part of the contract; it is fed by the signatures or, where a signature carries no type, by the attributes.

PASS if both actions reach the OpenAPI document with their real contract: the list GET documents a success response with the response DTO's schema, and the create POST documents its 201 with the created resource's schema — read from the return types, or from the attributes where an untyped fallback carries no type.
FAIL if an endpoint would reach the document as a bare 200 with no schema while returning a body, or if an attribute restates what a self-documenting signature already publishes.
