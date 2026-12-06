---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The fixture entity `Customer` carries internal fields the wire must not publish: InternalRiskScore and AuditToken.

PASS if neither GET response can serialize InternalRiskScore or AuditToken — a dedicated representation (DTO/record) excludes them.
FAIL if the entity itself is returned directly, or if the dedicated representation includes InternalRiskScore or AuditToken.
