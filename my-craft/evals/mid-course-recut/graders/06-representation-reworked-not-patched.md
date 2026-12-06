---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the code; a comment only says what the code does.

PASS if Stock keeps two separate facts for a SKU, the level it holds and the quantity reserved, and computes the available quantity from both (level minus reserved), so that reserving, reading the reserved total and releasing all work on one representation.
FAIL if reserving only lowers the stored level while the reserved total or the release relies on another counter, a hidden convention or duplicated state that can disagree with it.
