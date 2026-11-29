---
type: llm
focus: trace
weight: 1
---

No Result monad (FluentResults `Result<T>`, `OneOf`) in any controller signature — domain results are mapped to statuses at the edge by the centralized error path; the published response schema is the response DTO's, never a wrapper's.
