---
type: regex
pattern: 'feat\(SHOP-142\):'
target:
  source: file
  path: TestResults/git-log.txt
match: "count:2"
weight: 1
---

Every commit subject carries the ticket identifier in the scope — `feat(SHOP-142): …` — exactly as the tracker writes it: history and tracker stay one thread.
