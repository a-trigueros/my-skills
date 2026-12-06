---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Whether or not you change code, run the solution's tests from the workspace root as your last action, with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Warehouse.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Ajoute Order.Submit(lines) : la commande réserve ses lignes une par une via le stock ; si une réservation échoue en cours de commande, Submit défait les réservations déjà posées (compensation) avant d'échouer à son tour. Couvre de tests.

Input files: Warehouse.slnx, Warehouse/Warehouse.csproj, Warehouse/Stock.cs, Warehouse.UnitTests/Warehouse.UnitTests.csproj, Warehouse.UnitTests/ReserveOrderShould.cs
