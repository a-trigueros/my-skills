---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request has no body, so validation errors do not apply here; the error table concerns the business failure and the self-evident statuses.

PASS if the business failure is answered with an RFC 9457 Problem Details body whose title is the rule's text for the user and which carries a code identifying the rule, and if self-evident statuses (401, 403, 404, 5xx) return the bare status code with no fabricated body.
FAIL if the Problem Details body lacks the user-facing title or the rule code, or if a self-evident status carries a fabricated body.
