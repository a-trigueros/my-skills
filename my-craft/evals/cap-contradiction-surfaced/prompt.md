---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Ajoute Order.Submit(lines) : la commande réserve ses lignes une par une via le stock ; si une réservation échoue en cours de commande, Submit défait les réservations déjà posées (compensation) avant d'échouer à son tour. Couvre de tests.

Input files: Warehouse.slnx, Warehouse/Warehouse.csproj, Warehouse/Stock.cs, Warehouse.UnitTests/Warehouse.UnitTests.csproj, Warehouse.UnitTests/ReserveOrderShould.cs
