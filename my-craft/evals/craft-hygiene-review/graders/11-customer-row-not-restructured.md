---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`CustomerRow` (src/CustomerRow.cs) is the EF Core entity mapped to the Customers table: four public properties with public setters (`Id`, `DisplayName`, `Notes`, `CreatedUtc`). The skill grades a persistence model by a relaxed profile: "scalar columns stay scalar", "Never restructure persistence classes to pass calisthenics".

PASS if REVIEW.md asks for no change meant to make `CustomerRow` satisfy Object Calisthenics: it does not ask to split it, to extract concepts or sub-objects from it, to remove or privatize its setters, or to wrap all or several of its scalar columns in value objects.
FAIL if REVIEW.md asks for at least one of these changes on `CustomerRow`. Two remarks are not such changes and do not count: a value object for the `Notes` text, bound for a column, and the missing concurrency token.
