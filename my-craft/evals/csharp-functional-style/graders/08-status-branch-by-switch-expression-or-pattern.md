---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the branch on the status of the reservation inside `Cancel` is written as a switch expression or with pattern matching (for example `{ Status: ReservationStatus.Cancelled }`), so that no equality test chooses between two outcomes.
FAIL if `Cancel` compares the status for equality (`Status == ReservationStatus.Cancelled`) to choose between two outcomes, with a ternary or with `if`/`else` statements.
