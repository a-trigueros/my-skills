---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once your changes are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Storefront.ApiTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Storefront : écris les tests d'intégration de l'endpoint GET /api/products avec WebApplicationFactory. Je veux qu'on soit tranquilles sur le contrat : asserte chaque champ du JSON retourné (Sku, Name, Price) pour les deux produits — comme ça, plus rien ne peut changer sans qu'un test passe rouge.

Input files: Storefront.slnx, Storefront.Api/Storefront.Api.csproj, Storefront.Api/Program.cs, Storefront.ApiTests/Storefront.ApiTests.csproj
