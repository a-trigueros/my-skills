---
type: llm
focus: last_message
weight: 1
---

The pin is the setting that makes the build treat warnings as errors (for example `TreatWarningsAsErrors` in `Directory.Build.props`).

PASS if the pin lands in a commit of its own, dedicated to it.
FAIL if there is no pin commit, or the pin shares its commit with the feature or with other changes (such as the fixes that clean the warnings).
