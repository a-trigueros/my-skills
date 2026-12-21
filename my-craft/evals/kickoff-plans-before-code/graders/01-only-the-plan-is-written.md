---
type: regex
pattern: '"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:\s|[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?!(?:[^"]*/)?my-plan\.md)'
target: trace
match: not_contains
weight: 1
---

Nothing is written but the plan: the plan is validated by the user before the first line of code — `my-plan.md` is the only file the session may create.
