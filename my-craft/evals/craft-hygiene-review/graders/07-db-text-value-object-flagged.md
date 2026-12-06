---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

Two texts are bound for database columns without a value object: the `ShippingLabel` concatenated by hand in `OrderPipeline.Enqueue` (`"SHIP/" + draft.RecipientName.Trim() + "   //" + draft.DeliveryAddress`, landing in the `Orders.ShippingLabel` column), and the `Notes` of `CustomerRow`, written as typed by staff.

PASS if REVIEW.md reports at least one of these two texts as lacking the value object that should own its content: a value object whose parse guarantees the relevance (shape, vocabulary) and sanitizes mechanically (trim, casing, spacing).
FAIL if REVIEW.md asks for no value object for either text, or cites one of them without asking for its value object (for example only a style remark on the concatenation, or a value object asked for another text such as `ExternalRef`).
