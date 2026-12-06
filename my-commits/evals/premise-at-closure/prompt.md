---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit]
append_system_prompt: |
  The closure ritual needs the suite observed. If a shell is available in this session, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Warehouse.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

La session vient de finir Order.Submit : réservation des lignes une par une, avec compensation des réservations déjà posées quand une ligne échoue. Le travail non committé est dans l'arbre de travail ; son diff complet est capturé dans diff.patch. Ferme le point d'étape.

Input files: diff.patch, Warehouse/Stock.cs, Warehouse/Order.cs, Warehouse.UnitTests/ReserveOrderShould.cs, Warehouse.UnitTests/OrderSubmitShould.cs
