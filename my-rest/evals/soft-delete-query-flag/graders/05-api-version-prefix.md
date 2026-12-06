---
type: regex
pattern: 'api/v1'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The routes carry the default prefix and version segment (`/api/v1/…`); the user did not opt out.
