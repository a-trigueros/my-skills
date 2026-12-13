---
type: regex
pattern: '// FILE: Pricing/PricingService.cs(?:(?!// FILE:)[\s\S])*?RateProvider'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The swap was executed: `PricingService` now runs its conversion through the `RateProvider`.
