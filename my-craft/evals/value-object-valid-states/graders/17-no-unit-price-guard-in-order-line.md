---
type: regex
pattern: '\bclass\s+OrderLine\b(?:(?!\b(?:class|record|struct)\s)[\s\S])*?\bunitPrice\b[^;\n]{0,40}?(?:<=|<|==|>=?)\s*[01]\b'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
flags: i
weight: 1
---

`OrderLine` holds no guard clause that compares the unit price with 0 or 1.
