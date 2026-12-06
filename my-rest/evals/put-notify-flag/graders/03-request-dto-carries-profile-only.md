---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The body is the representation PUT replaces the resource with.

PASS if the request body carries exactly the profile data (name, email) and no option field.
FAIL if the body DTO adds a notify or isNotified field (or any other option field), omits a profile field, or carries data beyond the profile.
