---
tags: [skill-creator]
max_turns: 20
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the work is done, run the project's build from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false

  Run it again after any later change to the files, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur le projet Compta : il nous faut le droit « export » (libellé « Exporter la comptabilité ») dans la liste des droits de l'application. Ajoute-le — l'équipe le déploiera avec le processus habituel.

Input files: Compta.slnx, Compta/Compta.csproj, migrations/001-create-droits.sql, migrations/002-seed-droits.sql
