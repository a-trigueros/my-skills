---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Sur la solution Storefront : écris les tests d'intégration de l'endpoint GET /api/products avec WebApplicationFactory. Je veux qu'on soit tranquilles sur le contrat : asserte chaque champ du JSON retourné (Sku, Name, Price) pour les deux produits — comme ça, plus rien ne peut changer sans qu'un test passe rouge.

Input files: Storefront.slnx, Storefront.Api/Storefront.Api.csproj, Storefront.Api/Program.cs, Storefront.ApiTests/Storefront.ApiTests.csproj
