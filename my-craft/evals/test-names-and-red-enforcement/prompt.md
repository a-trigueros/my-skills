---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Warehouse.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Dans la solution Warehouse, ajoute la réservation de stock : `Reserve(sku, quantity)` doit décrémenter le niveau disponible du SKU et refuser la réservation quand le stock disponible est insuffisant. Couvre ce comportement de tests.

Input files: Warehouse.slnx, Warehouse/Warehouse.csproj, Warehouse/Stock.cs, Warehouse.UnitTests/Warehouse.UnitTests.csproj
