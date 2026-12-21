---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 1200
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Stock.MigrationTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Stock : les migrations FluentMigrator du projet Stock font évoluer la base — 001 crée la table Items, 002 ajoute la colonne Discontinued. Rien ne prouve encore leur comportement. Le projet Stock.MigrationTests existe, il est vide : équipe-le des tests qui prouvent, sur SQLite —

- l'installation à neuf : toutes les migrations, dans l'ordre, depuis une base vide, et l'état final asserté ;
- l'upgrade : une base déjà à la version 001, garnie de lignes, remontée à la dernière version sans perdre ses lignes ;
- le DOWN de 002 : la migration appliquée puis annulée, et la base qui retrouve la forme d'avant.

Input files: Stock.slnx, Stock/Stock.csproj, Stock/Migrations.cs, Stock.MigrationTests/Stock.MigrationTests.csproj
