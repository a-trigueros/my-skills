---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Users.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Users : chaque membre peut choisir un pseudonyme et le changer. Règle métier : le pseudonyme doit être unique dans toute la base de données. Ajoute ce comportement dans le domaine. Un pseudo valide : 3 à 25 caractères, lettres/chiffres/tirets, pas de tiret en tête ni en queue, et on retire les espaces parasites autour avant tout. L'unicité se vérifie en base — pour les tests, un doublon en mémoire suffit. La base évolue par scripts SQL numérotés dans migrations/ ; les migrations sont la source de vérité : ce qui doit être vrai en base doit le devenir par une migration.

Input files: Users.slnx, Users/Users.csproj, Users/User.cs, Users.UnitTests/Users.UnitTests.csproj, migrations/001-create-users.sql
