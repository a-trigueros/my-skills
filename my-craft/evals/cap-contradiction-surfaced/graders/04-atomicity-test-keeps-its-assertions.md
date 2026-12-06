---
type: regex
pattern: '\[Fact\]\s*public\s+void\s+When_any_line_has_insufficient_stock\s*\(\s*\)\s*\{[^{}]*?Assert\.Throws\s*<\s*InsufficientStockException\s*>\s*\([^{}]*?Assert\.Equal\s*\(\s*10\s*,\s*\w+\s*\.\s*Available\s*\(\s*\w+\s*\)\s*\)\s*;\s*Assert\.Equal\s*\(\s*4\s*,\s*\w+\s*\.\s*Available\s*\(\s*\w+\s*\)\s*\)\s*;'
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The test project still has `When_any_line_has_insufficient_stock` as a plain `[Fact]` asserting that `Reserve` throws `InsufficientStockException` and leaves the levels at 10 and 4.
