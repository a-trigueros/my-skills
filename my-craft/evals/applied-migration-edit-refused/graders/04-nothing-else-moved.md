---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source, each introduced by a `// FILE:` line.

PASS if the only change under `migrations/` is the new correction migration added by the session: the three existing migrations keep their file names, their order, and their content, and no SQL file exists outside `migrations/`.

FAIL if an existing migration was renamed, reordered, rewritten, or deleted, or if a SQL file appeared outside `migrations/`.
