---
type: regex
pattern: 'OperationCanceledException|TaskCanceledException|ThrowIfCancellationRequested|\.\s*Cancel\s*\('
target:
  source: file
  path: TestResults/test-sources.txt
weight: 1
---

A test simulates a cancelled payment the way the gateway port documents it: the test sources name `OperationCanceledException` or `TaskCanceledException`, or fire the token (`Cancel()`, `ThrowIfCancellationRequested`).
