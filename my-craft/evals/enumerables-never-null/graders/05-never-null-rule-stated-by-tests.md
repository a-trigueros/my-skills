---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the test sources of the solution, each introduced by a `// FILE:` line.
PASS if the tests state the never-null knowledge where it lives: an `InvoiceShould` (or equivalent `<Type>Should`) test asserts directly that an invoice built without detail lines — through the path that used to produce null (the mapper fed a settlement invoice with no detail rows, or the constructor) — exposes `Lines` as an empty collection, never null (IsEmpty, or IsNotNull with Count 0), and that `TotalAmount` over empty lines is 0. Failure cases, if any, live in a nested `Fail` as `When_<business reason>` methods.
FAIL if the knowledge is missing, or pinned only transitively through `AccountingExport.Export`, or asserted on a hand-built list instead of that construction path.
