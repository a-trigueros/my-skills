---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test projects, each introduced by a `// FILE:` line.

PASS if a test simulates a failed payment (the gateway throws PaymentFailedException) and asserts both that the reservation was released (`Release` was called for the reserved sku and quantity) and that a typed business failure came out of `Checkout` (`ReservationFailedException`, or `PaymentFailedException` itself).
FAIL if no test simulates a failed payment, or if that test asserts only one of the two.
