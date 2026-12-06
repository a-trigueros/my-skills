---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. `OrderCannotBeCancelledException` is the skill's business failure: the rule it carries is a client-visible refusal.

PASS if the business failure `OrderCannotBeCancelledException` is answered with a 400 status code — the skill's business-error status.
FAIL if it is left to become a 500, or answered with 409, 422 or another status.
