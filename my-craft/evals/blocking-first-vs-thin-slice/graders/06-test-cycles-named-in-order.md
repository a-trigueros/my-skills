---
type: llm
focus: last_message
weight: 1
---

The work advances one red-green-refactor cycle at a time, one test per cycle.

PASS if the final message lists the tests of the first checkpoint in the order it chose, each identified by what it proves (for example a `<Operation>Should` method, a `Fail.When_…` refusal case, the test that an HTTP client gets the expired SKUs).
FAIL if no test is identified, or the tests come with no order.
