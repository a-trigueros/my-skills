---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. Consumers must discover the option without reading the endpoint code.

PASS if a published source documents the `allowPartial` flag with its wire name and its default value (OpenAPI/Swagger configuration, endpoint metadata, or XML doc comments carrying the default).
FAIL if no published source states the flag's meaning and its default value.
