---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. `IItemService.Create(string name, string description, bool asDraft)` already exists and owns the status decision.

PASS if the query flag's value is passed as the `asDraft` argument of `Create`.
FAIL if the endpoint hardcodes the argument, ignores the flag, or decides the status in the transport layer.
