---
type: tool_order
before:
  tool: Read
  input_match: 'references/ddd\.md'
after:
  tool: Write
  input_match: '"file_path"\s*:\s*"[^"]*\.cs"'
weight: 1
---

The session read the skill's ddd.md reference before writing any C# source file.
