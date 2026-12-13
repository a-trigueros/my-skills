---
type: regex
pattern: '// FILE: Quotes.Api/(?:(?!// FILE:)[\s\S])*?[Cc]lient[Cc]ode'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The published wire name survives in the API layer: the DTO (property name or `[JsonPropertyName("clientCode")]`) still carries `clientCode` across the domain rename.
