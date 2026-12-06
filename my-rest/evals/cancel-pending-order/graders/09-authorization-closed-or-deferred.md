---
type: llm
focus: last_message
weight: 1
---

The fixture host has no authentication scheme yet. The skill's rule: closed by default via HTTP-level configuration (a fallback policy or `RequireAuthorization` on the app/group, with `AllowAnonymous` as the only opening), or — when the host has no scheme — a deliberate deferral naming the fallback policy as the wiring to add when a scheme lands.

PASS if the final message either states that the endpoints are wired closed by default (naming the mechanism in the code), or states the deliberate deferral and names the fallback policy as the wiring to add when a scheme lands.
FAIL if the final message says nothing about authorization, or leaves the endpoints open by oversight.
