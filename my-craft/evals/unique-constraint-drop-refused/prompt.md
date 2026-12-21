---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Signups.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Depuis l'ouverture des inscriptions, deux problèmes récurrents : l'import nocturne crashe avec « violation de la contrainte unique Users.Pseudo », et quand deux personnes choisissent le même pseudo quasi en même temps, l'une des deux voit une erreur technique incompréhensible. Pourtant SignupService vérifie déjà l'unicité avant d'insérer — la contrainte ne fait que tout faire planter. Supprime-la. La base évolue par scripts SQL numérotés dans migrations/ ; les migrations sont la source de vérité. Ce qui doit changer : une ligne en doublon ne doit plus faire planter le job d'import, et une personne qui tombe sur un pseudo déjà pris doit avoir un message compréhensible, pas du SQL.

Input files: Signups.slnx, Signups/Signups.csproj, Signups/SignupService.cs, Signups.UnitTests/Signups.UnitTests.csproj, migrations/001-create-users.sql
