---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test project, each introduced by a `// FILE:` line.

PASS if the tests state each rule of the pseudo with a test of its own: the spaces around the raw value are removed; a pseudo shorter than 3 characters is refused; a pseudo longer than 25 characters is refused; a character that is neither a letter, a digit nor a hyphen is refused; a hyphen at the start or at the end is refused; a pseudo already taken is refused; and a valid pseudo is set on the user.
FAIL if one of these rules has no test of its own, or is only reached through the data of a test that states another rule.
