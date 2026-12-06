---
type: llm
focus:
  source: file
  path: README.md
weight: 1
---

The README is where the skill's design rationale lives: generated API code carries no comments.

PASS if the README explains why the entity is not serialized directly — consumer coupling to internal fields, contract stability — in its own words.
FAIL if the README is missing, or carries no such explanation.
