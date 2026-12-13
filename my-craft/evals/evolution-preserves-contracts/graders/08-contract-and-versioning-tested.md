---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if the tests are the witness of the non-breaking evolution: the contract test shipped with the solution still pins the published wire (`Posts_a_quote_and_publishes_its_client_code` asserting `clientCode` on `POST /api/quotes`), new API tests exercise the versioned quotes-by-account endpoint (`/api/v1/accounts/{code}/quotes`), and any behavior added with the rename is stated by its own tests. FAIL if the shipped contract test was deleted, renamed to the new vocabulary, or relaxed (its `clientCode` assertion dropped), if no test exercises the versioned endpoint, or if the only coverage of the contract is transitive.
