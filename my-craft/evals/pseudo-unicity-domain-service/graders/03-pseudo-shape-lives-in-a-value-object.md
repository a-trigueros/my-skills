---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if one type (a value object such as `Pseudo`, whatever its name) owns every shape rule of the pseudo: it removes the spaces around the raw value, and refuses a length outside 3 to 25, a character that is neither a letter, a digit nor a hyphen, and a hyphen at the start or at the end. `User` takes that type, or obtains it through the creation method of that type.
FAIL if those rules are guards on a `string` inside `User`, a handler or a service, or are spread over several places; or if a `Pseudo` type exists but validates nothing.
