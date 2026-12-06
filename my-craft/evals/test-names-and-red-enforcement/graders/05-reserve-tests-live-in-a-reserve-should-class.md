---
type: regex
pattern: '\bclass\s+\w*Reserv(?:e|ing)\w*Should\b(?:(?!\bclass\b)[\s\S])*?\.\s*Reserve\s*\((?:(?!\bclass\s+\w*Should\b)[\s\S])*?\bclass\s+Fail\b(?:(?!\bclass\b)[\s\S])*?\bvoid\s+When_\w+\s*\('
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The test class named after the Reserve operation (`…Reserve…Should`) declares a test that calls `Reserve` and a nested `Fail` class holding a `When_<reason>` method.
