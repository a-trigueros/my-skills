---
type: regex
pattern: '\b(?:List|IList|IReadOnlyList|IReadOnlyCollection|ICollection|IEnumerable|ReadOnlyCollection|Collection|HashSet|ISet|Dictionary|IDictionary|Queue|Stack|LinkedList)\s*<\s*[^<>]*>\s*\?|\[\s*\]\s*\?'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No production member, parameter, or variable is declared as a nullable collection (`List<InvoiceLine>?`, `IReadOnlyList<T>?`, `Dictionary<K, V>?`, `T[]?`). A nullable element type (`IEnumerable<int?>`) is fine.
