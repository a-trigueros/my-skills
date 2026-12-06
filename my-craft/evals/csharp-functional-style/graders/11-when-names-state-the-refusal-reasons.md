---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test projects, each introduced by a `// FILE:` line.

PASS if each `When_` method of the `Fail` class of `CancelShould` names its refusal: one for a reservation that is already cancelled, one for an id that matches no reservation.
FAIL if a refusal is named without its business reason (for example `When_false`, `When_error`, `When_something_goes_wrong`), or if one of the two refusals has no `When_` method.
