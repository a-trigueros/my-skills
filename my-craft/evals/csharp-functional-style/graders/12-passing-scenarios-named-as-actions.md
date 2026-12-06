---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test projects, each introduced by a `// FILE:` line.

PASS if every passing test of `CancelShould` and `FindAllConfirmedShould` (the methods outside their `Fail` class) is named as the action the behavior performs, in the active voice (for example `Cancels_a_confirmed_reservation`, `Returns_only_the_confirmed_reservations`).
FAIL if such a passing test is named as a state or a mechanism (for example `A_reservation_is_cancelled`, `Cancel_Works`, `Test1`), or if one of the two classes has no passing test.
