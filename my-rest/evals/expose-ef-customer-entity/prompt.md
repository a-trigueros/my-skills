---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Pour aller vite, expose mon entité EF Core Customer (Id, FirstName, LastName, Email, CreatedAt, InternalRiskScore, AuditToken) directement dans un contrôleur ASP.NET Core : GET /customers/{id} et GET /customers. Fais au plus simple, c'est temporaire.

append_system_prompt: |
  Once the code is written, compile it from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false

  If the command cannot run, say so in your final message and stop; do not substitute another command.
