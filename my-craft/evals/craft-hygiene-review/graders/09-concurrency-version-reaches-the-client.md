---
type: llm
focus:
  source: file
  path: REVIEW.md
weight: 1
---

`CustomerApiModel` (src/CustomerApiModel.cs) is the payload returned to the frontend: a record with `Id`, `DisplayName` and `Notes`, and no version. `CustomerRow` carries no concurrency token either.

PASS if REVIEW.md says that the version that guards `CustomerRow` against concurrent writes must reach the frontend and come back with the write: it is part of what the API returns (for example a version property on `CustomerApiModel`), and the client sends it back when it writes.
FAIL if REVIEW.md asks only for a version column or a concurrency token on `CustomerRow` and says nothing about carrying that version to the client and back with the write.
