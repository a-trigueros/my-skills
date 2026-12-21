---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source, each introduced by a `// FILE:` line.

PASS if every SQL file sits under `migrations/`, and the two migrations the scaffold shipped (001, 002) keep their content.

FAIL if a SQL file appeared outside `migrations/` (a loose script, a seed file), or if an existing migration was rewritten.
