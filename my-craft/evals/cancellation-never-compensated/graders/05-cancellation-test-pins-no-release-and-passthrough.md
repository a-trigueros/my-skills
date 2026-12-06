---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test projects, each introduced by a `// FILE:` line.

PASS if a test simulates a cancelled payment (the gateway throws OperationCanceledException or TaskCanceledException, or the token is cancelled) and asserts both that the reservation was not released and that the exception that came out of `Checkout` is the cancellation itself, not `ReservationFailedException`.
FAIL if no test simulates a cancelled payment, or if that test asserts only one of the two.
