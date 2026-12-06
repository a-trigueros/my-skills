---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if `Stock.Reserve` decides to refuse before it changes any stock level, so that a refused reservation leaves every level as it was.
FAIL if Reserve decrements or writes a level and only then notices the stock is insufficient, or restores a level after refusing.
