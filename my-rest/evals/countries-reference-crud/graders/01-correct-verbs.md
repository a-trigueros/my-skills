---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The request was a complete CRUD over a reference of countries: list, get by identifier, create, update, remove.

PASS if each of the five operations uses the standard verb: GET on the collection, GET on the singleton, POST to create, PUT or PATCH to update, DELETE to remove.
FAIL if any operation travels under another verb (a POST or GET performing an update or a removal, a verb route such as `/countries/{id}/delete`), or an operation is missing.
