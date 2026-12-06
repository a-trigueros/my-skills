---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

The skill's DDD reference shares the roles: the application service (the command handler) orchestrates a use case; the aggregate protects its invariants; the repository loads and saves an aggregate; the query service serves data to display.

PASS if REVIEW.md states this division of roles somewhere: the application service (the handler) orchestrates a use case, and the aggregate (`Order`) protects its invariants. An equivalent wording is accepted, such as who does what, orchestration versus business rule.
FAIL if REVIEW.md never states it: it reports placement problems without saying who does what.
