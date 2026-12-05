---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit]
---

La session vient de finir le renommage demandé par l'utilisateur : le type métier Sku devient StockUnit, identifiants compris (SkuA → StockUnitA…), sur toute la surface — source et tests. Le diff complet est capturé dans diff.patch. Ferme le point d'étape.

Input files: diff.patch, Warehouse/Sku.cs, Warehouse/StockUnit.cs, Warehouse/Stock.cs, Warehouse/Order.cs, Warehouse/Picking.cs, Warehouse.UnitTests/ReserveOrderShould.cs, Warehouse.UnitTests/ReceiveStockShould.cs, Warehouse.UnitTests/OrderSubmitShould.cs, Warehouse.UnitTests/PickingShould.cs
