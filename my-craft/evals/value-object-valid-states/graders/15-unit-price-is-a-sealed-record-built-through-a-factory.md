---
type: regex
pattern: '^(?=[\s\S]*\bsealed\s+record\s+(?:class\s+)?UnitPrice\b)(?![\s\S]*\bpublic\s+UnitPrice\s*\()(?=[\s\S]*\bprivate\s+UnitPrice\s*\()(?=[\s\S]*\bpublic\s+static\s+UnitPrice\s+\w+\s*\()'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`UnitPrice` is a `sealed record` class with a private constructor and a static factory, and no public constructor.
