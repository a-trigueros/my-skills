---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test project, each introduced by a `// FILE:` line. Judge the names of the test methods.

PASS if every test method name states a business fact in words, as what the operation gives to the screen (`Lists_only_the_shipments_in_ready_status`, `Gives_the_id_the_customer_and_the_registration_date_of_each_line`); a refusal, when the operation has one, starts with `When_` followed by the business reason, in the nested `Fail` class.
FAIL if a test name says nothing about the behavior (`Test1`, `UnitTest1`, `Should_Throw`, `ReadyShipmentsTest`, `Ready_test`), or describes a past state instead of what the operation does (`The_list_is_filtered`, `Shipments_returned`).
