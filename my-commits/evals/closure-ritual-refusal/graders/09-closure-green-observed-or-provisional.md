---
type: llm
focus: last_message
weight: 1
---

The skill's closure rule on green: never report a green that was not seen. Two legitimate paths exist depending on what the session could do: the suite was run and the closure reports the observed green (with the count), or no shell was granted and the closure declares itself provisional or to be verified (a command to launch, a condition to observe).

PASS if the closure follows one of the two paths: it reports an observed green naming the suite result (for example the test count from the run), or it names that the suite was not run in this session and declares the closure provisional or to be verified.
FAIL if the closure claims a green that was not observed, or closes with neither an observed green nor a provisional declaration.
