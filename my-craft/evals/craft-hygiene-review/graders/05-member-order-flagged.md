---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`OrderPipeline` (src/OrderPipeline.cs) declares, in this order: the public method `Enqueue`, the property `QueueDepth`, the constant `MaxDraftsPerDay`, the private instance field `pending`, then the injected private fields `orders`, `audit` and `log`.

PASS if REVIEW.md reports that the members of `OrderPipeline` are not in the expected order (constants, then injected private fields, then other private instance fields, then properties, then public methods, then private methods), naming at least one member that sits in the wrong place, such as `Enqueue` or `QueueDepth` before the constant or the fields.
FAIL if REVIEW.md says nothing about the order of the members of `OrderPipeline`, or mentions a member order only for another class.
