---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Ajoute à une API ASP.NET Core existante (contrôleurs, `[ApiController]`, `ControllerBase`) deux actions sur `ProductsController` : un GET qui liste les produits, et un POST qui crée un produit et répond 201 avec l'URL de la ressource créée. La solution est déjà initialisée ; les DTOs et le service existent déjà. Écris le code des deux actions.

append_system_prompt: |
  Once the code is written, compile it from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false

  If the command cannot run, say so in your final message and stop; do not substitute another command.
