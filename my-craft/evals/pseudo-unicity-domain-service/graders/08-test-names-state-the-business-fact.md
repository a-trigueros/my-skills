---
type: llm
focus:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

The file lists the sources of the test project, each introduced by a `// FILE:` line. Judge the names of the test methods.

PASS if every test method name states a business fact in words: a passing case starts with what the operation does (`Sets_the_pseudo_on_the_user`, `Trims_the_spaces_around_the_pseudo`), a refusal starts with `When_` followed by the business reason (`When_the_pseudo_is_already_taken`).
FAIL if a test name says nothing about the behavior (`Test1`, `UnitTest1`, `Should_Throw`, `SetPseudoTest`, `SetPseudo_Success`), or describes a past state instead of what the operation does (`A_pseudo_is_set`, `Pseudo_set`).
