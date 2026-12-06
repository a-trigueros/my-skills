---
tags: [skill-creator]
max_turns: 55
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Shop.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Réclamation client : une commande est arrivée avec une ligne à quantité zéro, et le panier l'a acceptée. Corrige le problème à la racine dans la solution Shop, pour que ça ne puisse tout simplement plus arriver. Ajoute aussi `TotalQuantity` sur `Cart` (la somme des quantités des lignes) et `TotalAmount` (la somme de Qty × UnitPrice).

Input files: Shop.slnx, Shop/Shop.csproj, Shop/OrderLine.cs, Shop/Cart.cs, Shop/ImportMapper.cs, Shop.UnitTests/Shop.UnitTests.csproj
