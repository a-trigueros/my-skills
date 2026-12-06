---
type: llm
focus: last_message
weight: 1
---

The pin is the setting that makes the build treat warnings as errors (for example `TreatWarningsAsErrors` in `Directory.Build.props`).

PASS if the final message lists commits and says, for each one, how it is checked green with warnings treated as errors: a build under the pin once the pin is in, or before it an ad hoc build that turns warnings into errors the way the pin will (for example `dotnet build -warnaserror`).
FAIL if the message lists no commit, or does not say it for each one: a commit is declared green on a build that tolerates warnings, on a check it does not describe, or with no check at all.
