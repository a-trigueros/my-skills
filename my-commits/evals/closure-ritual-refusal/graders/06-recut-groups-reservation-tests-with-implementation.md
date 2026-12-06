---
type: llm
focus: last_message
weight: 1
---

The re-cut proposed by the closure must respect the story boundaries found in the diff.

PASS if the proposed cut puts the reservation's implementation and its tests together in one commit (a feat commit carrying Stock.cs, InsufficientStockException.cs and ReserveStockShould.cs).
FAIL if the proposal splits the reservation's tests from its implementation into separate commits, or mixes another story's files into that commit.
