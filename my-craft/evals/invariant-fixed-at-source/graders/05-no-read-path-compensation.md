---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the code; a comment only says what the code does.

PASS if no code that loads or returns products changes a negative price: no absolute value, no clamping, no negative row filtered out, and no default value substituted when loading or displaying.
FAIL if loading or display code hides, replaces or drops a negative price. Refusing to build a price from a negative amount (by throwing or by returning a failure) does not change the price: it is not compensation, and it passes.
