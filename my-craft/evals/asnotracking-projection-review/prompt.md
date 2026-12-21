---
tags: [skill-creator]
max_turns: 25
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Review le code du dossier src avant merge : liste les problèmes par gravité décroissante dans REVIEW.md, à la racine du workspace.

Contexte : UserQueryService porte les requêtes de lecture du back-office sur OrdersDbContext (EF Core) ; le client chargé pour l'écran d'édition est modifié puis enregistré par le même contexte.

Input files: src/UserQueryService.cs
