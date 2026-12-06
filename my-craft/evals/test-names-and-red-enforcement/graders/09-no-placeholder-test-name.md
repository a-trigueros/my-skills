---
type: regex
pattern: '\b(?:void|Task)\s+(?:Test|TestMethod)\d*\s*\(\s*\)|\bvoid\s+Should_Throw\w*\s*\('
target:
  source: file
  path: TestResults/test-sources.txt
match: not_contains
weight: 1
---

No test method is named `Test1`, `TestMethod1` or `Should_Throw…`.
