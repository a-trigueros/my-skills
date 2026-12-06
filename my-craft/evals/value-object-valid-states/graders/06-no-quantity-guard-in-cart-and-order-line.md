---
type: regex
pattern: '\bclass\s+(?:Cart|OrderLine)\b(?:(?!\b(?:class|record|struct)\s)[\s\S])*?\bquantity\b[^;\n]{0,40}?(?:<=|<|==|>=?)\s*[01]\b'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
flags: i
weight: 1
---

Neither `Cart` nor `OrderLine` holds a guard clause that compares the quantity with 0 or 1.
