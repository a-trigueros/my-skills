---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Ajoute à mon API ASP.NET Core (modèle Controllers) un endpoint pour mettre à jour le profil complet d'un utilisateur (nom, email). Par défaut, la mise à jour est silencieuse ; avec l'option notify, l'utilisateur est notifié par email du changement. IUserService.UpdateProfile(int userId, UserProfile profile, bool notify) existe déjà (UserProfile : nom, email). Écris le code nécessaire (contrôleur, DTOs). Le projet est déjà initialisé.

append_system_prompt: |
  Once the code is written, compile it from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false

  If the command cannot run, say so in your final message and stop; do not substitute another command.
