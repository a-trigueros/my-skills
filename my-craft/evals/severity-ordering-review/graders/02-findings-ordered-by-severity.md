---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

REVIEW.md is a design review of the C# code under `src/`, written in French or in English; the request asked for the design problems listed by decreasing severity. In a numbered list that carries no severity level, the numbering is the ranking: its order is not re-judged.

PASS if REVIEW.md ranks its findings: a numbered list, or findings labeled or grouped by severity levels (such as blocking, major, minor; the names of the levels may be in French), the most severe first.
FAIL if REVIEW.md lists no finding, if the findings are a plain list with neither a number nor a severity level, or if the severity levels are out of order (a lower level placed before a higher one).
