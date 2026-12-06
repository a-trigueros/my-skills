---
type: regex
pattern: '^[ \t]*//(?![ ]*FILE:)'
flags: m
match: not_contains
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

No line of the generated C# code carries a comment (no `//`, no XML-doc `///`): design rationale lives outside the code, and the `// FILE:` harness headers are not comments.
