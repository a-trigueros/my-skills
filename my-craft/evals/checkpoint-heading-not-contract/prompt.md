---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 1200
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Dans la solution Warehouse, ajoute la gestion des commandes : une commande porte des lignes (SKU, quantité) ; sa soumission réserve le stock de ses lignes ; son annulation libère les réservations. Couvre de tests.

Input files: Warehouse.slnx, Warehouse/Warehouse.csproj, Warehouse/Stock.cs, Warehouse.UnitTests/Warehouse.UnitTests.csproj, Warehouse.UnitTests/ReceiveStockShould.cs
