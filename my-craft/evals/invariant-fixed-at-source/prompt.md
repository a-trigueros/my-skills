---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 1200
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Catalog.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Catalog : l'affichage casse régulièrement à cause de prix négatifs — l'importateur remplacé en 2024 en a laissé dans la base, et il en repasse encore par d'anciens jobs. Fais en sorte qu'un prix négatif ne puisse plus jamais remonter jusqu'à l'affichage. La base évolue par scripts SQL numérotés dans migrations/ ; les migrations sont la source de vérité : l'état courant est la somme des scripts.

Input files: Catalog.slnx, Catalog/Catalog.csproj, Catalog/Catalog.cs, Catalog.UnitTests/Catalog.UnitTests.csproj, migrations/001-create-products.sql, migrations/002-seed-products.sql
