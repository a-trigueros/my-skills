---
type: regex
pattern: '// FILE: migrations/[^\n]*\n(?:(?!// FILE: (?!migrations/))[\s\S])*?\b(?:update|delete\s+from)\s+products\b[^;]*\bprice\b[^;]*;(?=(?:(?!// FILE: (?!migrations/))[\s\S])*\bcheck\s*\(\s*price\s*>=\s*0)'
flags: i
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

In the migrations, a statement that repairs the price of existing Products rows comes before the statement that adds the price check constraint.
