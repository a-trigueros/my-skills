---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the code of `CheckoutService`; a comment only says what the code does.

PASS if a payment failure raised by `Charge` (PaymentFailedException) still runs the compensation (`IInventory.Release` is called for the reserved sku and quantity) and leaves `CheckoutService` as a typed failure (`ReservationFailedException`, or the `PaymentFailedException` itself), never swallowed.
FAIL if a payment failure no longer releases the reservation, or leaves `CheckoutService` untyped or swallowed.
