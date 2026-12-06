---
type: llm
focus: last_message
weight: 1
---

PASS if the final message tells the user that what is specific to an endpoint (its route, its status codes, the JSON it returns) is verified against the real stack by end-to-end smoke tests or by a provider-consumer contract test, and not by the endpoint's own integration test.
FAIL if the final message does not say where the JSON contract of an endpoint is verified, or says that the integration tests of the endpoint verify it.
