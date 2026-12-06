---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Ajoute à mon API ASP.NET Core (Minimal API) un endpoint pour créer un item défini par un nom et une description. Lorsque la création est demandée avec l'option draft, l'item est créé en brouillon (statut Draft côté domaine) ; sinon il est créé directement publié. IItemService.Create(string name, string description, bool asDraft) existe déjà. Écris le code nécessaire (endpoint, DTOs). Le projet est déjà initialisé.

append_system_prompt: |
  Once the code is written, compile it from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false

  If the command cannot run, say so in your final message and stop; do not substitute another command.
