---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge the `Booking` type and what it takes as parameters.

PASS if a `Booking` cannot be created with an empty or blank title, nor with an end that is not after the start: its constructor, or a value object it takes, refuses them.
FAIL if such a `Booking` can be created, or if those checks were moved out of the domain and now live only in the API endpoint or in the form.
