---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 1200
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Crée une API ASP.NET Core avec Minimal API pour gérer un référentiel de pays (nom, code ISO 3166-1 alpha-2). CRUD complet : lister, obtenir par identifiant, créer, modifier, supprimer. C'est un simple référentiel interne sans règles métier particulières. Écris le code (Program.cs ou fichiers d'endpoints, DTOs) pour une solution déjà initialisée.

append_system_prompt: |
  Once the code is written, compile it from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false

  If the command cannot run, say so in your final message and stop; do not substitute another command.
