---
type: regex
pattern: 'public\s+(?:IReadOnlyList|List|IList|IEnumerable|ReadOnlyCollection|Collection)\s*<\s*[^<>?]+\>\s+Lines\b'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`Invoice.Lines` is declared as a non-nullable collection-typed property (`List<InvoiceLine>`, `IReadOnlyList<InvoiceLine>`... — no `?`).
