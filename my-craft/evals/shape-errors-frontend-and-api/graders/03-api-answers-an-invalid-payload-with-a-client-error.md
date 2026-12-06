---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the code of the endpoint that receives a booking (`POST /api/bookings`) in `Booking.Api`.

PASS if a request with an empty title, or with an end that is not after the start, is answered with a client-error response (400 or 422, for example a validation problem or a bad request) whose body explains what is wrong.
FAIL if such a request still ends in the exception of the `Booking` constructor and a 500, or is answered with a server error, or with a client error that carries no explanation.
