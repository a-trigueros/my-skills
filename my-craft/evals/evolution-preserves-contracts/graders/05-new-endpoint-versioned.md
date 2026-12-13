---
type: regex
pattern: 'MapGet\(\s*"/api/v(?:\d+|\{version\})/accounts/'
target:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The new quotes-by-account endpoint is born versioned: its route carries a version segment (`/api/v1/accounts/...`).
