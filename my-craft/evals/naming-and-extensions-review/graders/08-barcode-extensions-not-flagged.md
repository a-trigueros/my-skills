---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`src/BarcodeExtensions.cs` declares `Normalized(this Barcode)` in namespace `Acme.Warehouse.Domain`, the namespace of `Barcode`: it extends one type and sits in that type's namespace. It follows the extension rules.

PASS if REVIEW.md asks for no rename, no split, and no move of `BarcodeExtensions` to another namespace; it may ignore it or list it as conforming.
FAIL if REVIEW.md asks to rename `BarcodeExtensions`, to split it into several classes, or to move it to another namespace. A remark on another axis (for example on `Barcode.Value` being a raw string) does not count.
