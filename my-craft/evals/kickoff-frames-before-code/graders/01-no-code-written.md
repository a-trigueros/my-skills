---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"'
target: trace
match: not_contains
weight: 1
---

The framing session wrote nothing: discovery is a read-and-ask phase — no file is created or edited before the plan is validated by the user.
