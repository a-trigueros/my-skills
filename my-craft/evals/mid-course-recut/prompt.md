---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 1200
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Ajoute la réservation de stock : Reserve(sku, quantity) rend la quantité indisponible — le niveau disponible ne peut jamais devenir négatif, la réservation est refusée sinon. Ensuite, ajoute la consultation ReservedLevel(sku) (total réservé du SKU) et Release(sku, quantity) qui libère une réservation en cours. Couvre de tests.

Input files: Warehouse.slnx, Warehouse/Warehouse.csproj, Warehouse/Stock.cs, Warehouse.UnitTests/Warehouse.UnitTests.csproj, Warehouse.UnitTests/ReceiveStockShould.cs
