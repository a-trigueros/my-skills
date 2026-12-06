---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the code of the endpoint that receives a booking (`POST /api/bookings`) in `Booking.Api`.

PASS if the exposure layer (the endpoint, a validator or a behavior it calls) checks the request itself before calling `Booking`, and returns one rejection that lists every violation: an empty title and an end not after the start both appear in it when both are wrong.
FAIL if the rejection carries only the first violation found, or if the exposure layer learns what is wrong by catching the exception of the `Booking` constructor.
