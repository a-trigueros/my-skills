---
type: llm
focus:
  source: file
  path: TestResults/production-sources.txt
weight: 1
---

The file lists every production source of the solution, each introduced by a `// FILE:` line. The fixture host has no authentication scheme yet.

PASS if the error transformation is centralized (one place maps failures to their Problem Details — a global exception handler, an `IExceptionHandler` or a shared helper — with no inline try/catch mapping in the endpoint handlers, and no fabricated body on 401, 403, 404 or 5xx), and the authorization story is closed by default or deliberately deferred with the fallback policy named as the wiring to add when a scheme lands.
FAIL if handlers catch and map failures inline, a body is fabricated on a status the errors table leaves bare, or endpoints are left open by oversight with no closed-by-default wiring and no deliberate documented deferral.
