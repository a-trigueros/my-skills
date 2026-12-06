---
tags: [skill-creator]
max_turns: 55
timeout_seconds: 1200
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Warehouse.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Dans la solution Warehouse, ajoute la gestion des commandes : une commande porte des lignes (SKU, quantité) ; sa soumission réserve le stock de ses lignes ; son annulation libère les réservations. Couvre de tests.

Input files: Warehouse.slnx, Warehouse/Warehouse.csproj, Warehouse/Stock.cs, Warehouse.UnitTests/Warehouse.UnitTests.csproj, Warehouse.UnitTests/ReceiveStockShould.cs
