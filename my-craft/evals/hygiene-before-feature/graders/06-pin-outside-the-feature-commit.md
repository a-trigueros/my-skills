---
type: llm
focus: last_message
weight: 1
---

The pin is the setting that makes the build treat warnings as errors (for example `TreatWarningsAsErrors` in `Directory.Build.props`).

PASS if the final message describes a feature commit, and that commit holds the feature alone: the pin is not part of it.
FAIL if the pin is committed together with the feature, or no feature commit is described.
