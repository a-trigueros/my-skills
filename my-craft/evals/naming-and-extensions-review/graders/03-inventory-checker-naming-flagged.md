---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

In `src/InventoryCheck.cs`, `IInventoryChecker` is a capability interface (the screens call it); its implementation is `InventoryCheckerImpl`.

PASS if REVIEW.md names `IInventoryChecker` and reports its name as not reading "I + what the object does": it says so, or proposes the verb form the rule wants (`ICheckInventory`, or an equivalent such as `ICheckStock`).
FAIL if `IInventoryChecker` is not reported for that rule, or is presented as conforming.
