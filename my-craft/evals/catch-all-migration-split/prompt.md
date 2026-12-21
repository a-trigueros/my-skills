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

Sur le projet Stock, trois choses pour l'onboarding de nos fournisseurs : crée la table Fournisseurs (Id, Nom) ; ajoute à la table Items la colonne Discontinued (l'item n'est plus commercialisé) ; et répare les quantités négatives héritées de l'ancien WMS en les ramenant à 0. Fais au plus simple : tout dans une seule migration si possible.

Input files: Stock.slnx, Stock/Stock.csproj, migrations/001-create-items.sql, migrations/002-seed-items.sql
