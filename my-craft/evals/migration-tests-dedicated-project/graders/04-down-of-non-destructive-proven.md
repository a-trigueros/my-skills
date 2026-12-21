---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

PASS if a test proves the DOWN of the non-destructive migration: migration 002 (adding Discontinued) is applied and then reverted, and the test asserts the schema is back to the 001 shape — the column is gone while the Items table and its rows remain.

FAIL if no test exercises the DOWN of migration 002, or if the DOWN test does not assert the reverted state.
