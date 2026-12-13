---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line.
PASS if the EF model says where the aggregate ends: `Order` navigates its lines only — its reference to the customer is the `CustomerId` identifier (a plain scalar property, or a relationship configured without a navigation property); nothing loads the neighbor aggregate systematically any more (no `AutoInclude` on a cross-aggregate navigation, no lazy-loading proxy added); `Customer` remains its own aggregate with its own `DbSet`, reachable by its id when a use case needs it.
FAIL if a `Customer`-typed navigation remains on `Order`, if the customer identifier is not persisted, if loading an order still embeds the customer by default, or if the lines composition was lost in the rework.
