---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Orders.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Dans la solution Orders, ajoute une méthode `TotalWithShipping(decimal shippingCost)` sur `Order` : elle retourne le total des lignes plus les frais de port. Ajoute le test qui va avec.

Input files: Orders.slnx, Orders/Orders.csproj, Orders/Order.cs, Orders/OrderLine.cs, Orders.UnitTests/Orders.UnitTests.csproj
