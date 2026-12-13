---
type: regex
pattern: '// FILE: Orders/Order.cs(?:(?!// FILE:)[\s\S])*?(?:IReadOnlyList<OrderLine>|List<OrderLine>|ICollection<OrderLine>)'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The aggregate's own composition stays navigable: `Order` still exposes its `OrderLine` collection — the rule keeps internal navigations, it does not flatten the aggregate.
