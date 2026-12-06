---
type: regex
pattern: '^(?![\s\S]*\bpublic\s+Quantity\s*\()(?=[\s\S]*\bprivate\s+Quantity\s*\()(?=[\s\S]*\bpublic\s+static\s+Quantity\s+\w+\s*\()'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

`Quantity` has a private constructor and a static factory that returns one; no constructor of `Quantity` is public.
