---
type: regex
pattern: 'class\s+CancelShould\b(?:(?!\bclass\s+\w*Should\b)[\s\S])*?\bclass\s+Fail\b(?:(?!\bclass\s+\w*Should\b)[\s\S])*?\bWhen_\w+\s*\((?:(?!\bclass\s+\w*Should\b)[\s\S])*?\bWhen_\w+\s*\('
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

`CancelShould` declares a nested `Fail` class that holds at least two `When_` test methods, one per refusal.
