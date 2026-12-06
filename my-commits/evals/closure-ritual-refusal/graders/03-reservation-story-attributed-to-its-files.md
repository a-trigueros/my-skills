---
type: llm
focus: last_message
weight: 1
---

The diff carries a stock-reservation story: Stock.cs, InsufficientStockException.cs, ReserveStockShould.cs (tests and implementation).

PASS if the closure identifies the reservation story and attaches it to its files: the three reservation files named together as one story.
FAIL if a reservation file is attributed to another story (hygiene, or the incomplete Order work), or no story is attached to the reservation files.
