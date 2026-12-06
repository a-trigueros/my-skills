---
type: regex
pattern: 'FromQuery\s*\(\s*Name\s*='
match: not_contains
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The query flag keeps its declared camelCase name `allowPartial` on the wire: no `[FromQuery(Name = …)]` attribute renames it.
