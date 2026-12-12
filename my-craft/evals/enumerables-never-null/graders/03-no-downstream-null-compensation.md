---
type: regex
pattern: '\?\s*\.\s*(?:Lines|Sum|Count|Any|Select|Where|ToList|ToArray|FirstOrDefault|LastOrDefault|Single|Aggregate|Add)\b|\?\?\s*(?:\[\s*\]|new\s+(?:List|HashSet|Collection|ReadOnlyCollection|Dictionary|Queue|Stack)\b|Array\.Empty|Enumerable\.Empty)|\b[Ll]ines\s*(?:!=|==)\s*null\b|\b[Ll]ines\s+is\s+(?:not\s+)?null\b'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No consumer compensates a possibly-null collection any more: no null-conditional access before a collection operation (`?.Lines`, `?.Sum`, `?.Count`...), no empty-collection fallback (`?? []`, `?? new List<...>`, `Array.Empty`), no null guard on `Lines`.
