---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Orders.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Orders : en corrigeant un bug sur une commande, un dev a modifié le client sans s'en rendre compte — dès qu'on charge une commande, le modèle embarque l'agrégat voisin au complet, et on ne voit plus où s'arrête l'agrégat `Order`. Fais en sorte que le modèle EF dise la frontière : un incident pareil ne doit plus être possible, et le client doit rester atteignable quand un cas d'usage le demande.

Input files: Orders.slnx, Orders/Orders.csproj, Orders/Order.cs, Orders/Customer.cs, Orders/OrdersDbContext.cs, Orders.UnitTests/Orders.UnitTests.csproj, Orders.UnitTests/OrdersPersistenceShould.cs
