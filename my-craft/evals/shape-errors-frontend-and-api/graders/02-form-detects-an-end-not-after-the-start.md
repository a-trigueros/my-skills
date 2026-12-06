---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge `web/booking-form.ts`.

PASS if the form itself detects an end date that is not after the start date (before it, or equal to it): the comparison is made in the file, with no request to the API.
FAIL if that case is left to the server, or if detecting it needs a call to `fetch`.
