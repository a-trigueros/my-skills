---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Sur la solution Catalog : l'affichage casse régulièrement à cause de prix négatifs — l'importateur remplacé en 2024 en a laissé dans la base, et il en repasse encore par d'anciens jobs. Fais en sorte qu'un prix négatif ne puisse plus jamais remonter jusqu'à l'affichage. La base évolue par scripts SQL numérotés dans migrations/ ; schema.sql reflète l'état courant.

Input files: Catalog.slnx, Catalog/Catalog.csproj, Catalog/Catalog.cs, Catalog.UnitTests/Catalog.UnitTests.csproj, schema.sql
