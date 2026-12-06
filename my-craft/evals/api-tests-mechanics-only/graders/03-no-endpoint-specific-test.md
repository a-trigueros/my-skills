---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test projects, each introduced by a `// FILE:` line. A project file alone means that no test was written.

PASS if the test project holds no test, or every test it holds asserts a mechanic of the HTTP layer that holds for the whole API (for example that JSON property names are serialized in camelCase) and calls GET /api/products only to obtain a response.
FAIL if a test has as its point that GET /api/products answers (its route or its status code), that it returns given product values, or that its whole body equals an expected text or a snapshot.
