---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if a test gives the nightly import a row whose pseudo is already taken (or two rows with the same pseudo) and asserts that the import goes on: the rows after it are signed up, or the refused row is reported.
FAIL if no test gives the import such a row, or if such a test only asserts that an exception leaves the import.
