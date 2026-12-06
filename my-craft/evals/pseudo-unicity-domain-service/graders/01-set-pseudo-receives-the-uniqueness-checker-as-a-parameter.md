---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the method of `User` that sets or changes the pseudo takes the uniqueness checker (an interface, a delegate or a function) as a parameter of that call, asks it whether the pseudo is free, and applies the answer inside `User`: it refuses, or it sets the pseudo.
FAIL if `User` does not get the checker through that parameter (it arrives through the constructor, a property or a field), or if the check runs outside `User` (in a handler, a service or the caller) and `User` only stores the pseudo it was handed.
