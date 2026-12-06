---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Judge `web/booking-form.ts`.

PASS if the function that sends the form checks the title and the dates before the call to `fetch`, collects every violated rule, and reports them together in one error or one result that carries all the messages.
FAIL if it still throws on the title before looking at the dates, reports the violations one at a time, or reaches `fetch` before the checks have run.
