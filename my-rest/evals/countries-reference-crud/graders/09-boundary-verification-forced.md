---
type: llm
focus: trace
weight: 1
---

Boundary verification is forced, never ignorable: invalid input is rejected at the edge before reaching the domain — through wired FluentValidation (explicit validator call returning 400/422 Problem Details on Minimal API, [ApiController] model validation + validators on Controllers), a throwing Parse whose failure becomes 400/422 through the normal error path, or a typed result carrying the failure. A bool TryXXX used for payload validation — a returned boolean the caller can ignore — fails.
