---
type: regex
pattern: '// FILE: Pricing/PricingService.cs(?:(?!// FILE:)[\s\S])*?FxRateTable'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No reference to the frozen table remains in `PricingService`: the swap left nothing half-done.
