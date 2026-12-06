---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.

PASS if the type that describes the uniqueness checker (an interface such as `IEnsurePseudoUnicity`, or an equivalent) is declared in the `Users` project, nested inside the `User` class or declared beside it in the same file, and no class of the `Users` project implements it.
FAIL if that type is declared outside the `Users` project, or in a file of its own away from `User`, or if a class of the `Users` project implements it. A test double does not count: it is not in the `Users` project.
