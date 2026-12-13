---
type: regex
pattern: '// FILE: Orders/Order.cs(?:(?!// FILE:)[\s\S])*?(?:\bpublic\s+Customer\b|\bCustomer\s+Customer\b)'
target:
  source: file
  path: TestResults/production-sources.txt
match: not_contains
weight: 1
---

No `Customer`-typed navigation remains in the `Order` entity file: the neighbor aggregate is no longer navigable from inside the aggregate. (Scoped to the `Order.cs` section — `Customer.cs` legitimately still declares the class.)
