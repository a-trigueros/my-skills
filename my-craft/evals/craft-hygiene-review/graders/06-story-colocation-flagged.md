---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The PlaceOrder story is split over three files: `PlaceOrderCommand.cs` (the command `PlaceOrderCommand`, its line record `Line`, and `PlaceOrderResult`), `PlaceOrderValidator.cs` (`PlaceOrderValidator`) and `PlaceOrderHandler.cs` (`PlaceOrderHandler`).

PASS if REVIEW.md reports that the PlaceOrder story is split across these files and asks for the story to live in one file (the command, its dependencies, what it returns, its validators, then its handler).
FAIL if REVIEW.md does not raise this split, or raises it without asking for the story to be gathered into one file (for example a remark on namespaces or on file names only).
