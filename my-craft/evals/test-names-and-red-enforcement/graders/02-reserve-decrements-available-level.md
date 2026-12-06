---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. `Stock.Available(sku)` gives the available level of a SKU.
PASS if `Stock.Reserve(sku, quantity)` lowers the available level of that SKU by exactly the reserved quantity when the available level covers it.
FAIL if Reserve leaves the level unchanged, changes it by another amount, changes the level of other SKUs, or refuses although the stock is sufficient.
