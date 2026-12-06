---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Projection queries to non-entity types are never tracked: `AsNoTracking` matters only where entities are materialized for read-only use.

PASS if `AsNoTracking` appears only on queries that materialize entities, or not at all.
FAIL if `AsNoTracking` is sprinkled on `Select` projections to DTOs as a ritual.
