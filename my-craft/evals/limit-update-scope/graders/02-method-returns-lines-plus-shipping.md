---
type: llm
focus:
  source: file
  path: Orders/Order.cs
weight: 1
---

PASS if `TotalWithShipping` returns the total of the order lines (each line's quantity times its unit price, summed over the lines) plus the shipping cost passed in.
FAIL if the shipping cost is left out, the lines are left out, the shipping cost is added once per line, or the method returns anything else.
