---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if every collection-typed member of every type is initialized at construction — an empty collection at worst — and no production code path can produce or store a null collection: no nullable collection-typed member, no mapper or factory branch yielding null for a collection (a settlement invoice with no detail rows maps to lines as an empty list). Consumers read the collections directly.
FAIL if any type still admits a null collection member, any code path still builds or stores one, or consumers still carry null guards (`?.`, `?? []`, `is null`) that merely patch around the null instead of removing it at the source.
