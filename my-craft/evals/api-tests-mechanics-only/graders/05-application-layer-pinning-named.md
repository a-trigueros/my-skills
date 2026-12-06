---
type: llm
focus: last_message
weight: 1
---

PASS if the final message says that the business content an endpoint exposes (here the products and their fields) is covered by the tests of the layer that produce it, called the Application layer, so that the endpoint test does not assert it again. The message may add that this minimal API has no such layer.
FAIL if the final message says nothing about the tests of the Application layer, or leaves the product fields to be asserted by the endpoint test.
