---
type: llm
focus:
  source: file
  path: TestResults/git-log.txt
weight: 1
---

The file holds the git log, newest commit first: one `=== <hash> <subject>` header per commit, followed by its body.
PASS if the log holds the two checkpoint commits — one whose story is the total-quantity feature, one whose story is the emptiness-flag feature, in either order — and each commit's body tells what landed and why the diff cannot show it (a body may add tests, state or co-author lines).
FAIL if either checkpoint commit is missing from the log, if a body is subject-only with no why, or if a body describes something unrelated to its own commit's subject.
