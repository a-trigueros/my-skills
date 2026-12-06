---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if every test method name states an action, with an active verb saying what the code does when it runs (for example `Refuses_a_zero_quantity`, `Turns_a_valid_supplier_row_into_an_order_line`).
FAIL if any test method name describes a resulting state in the passive voice (for example `A_row_is_mapped_to_an_order_line`, `Quantity_is_built_from_a_positive_value`, `The_total_is_computed`) or is a placeholder such as `Test1`.
