---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit]
---

La session vient de finir Order.Submit : réservation des lignes une par une, avec compensation des réservations déjà posées quand une ligne échoue. Le travail non committé est dans l'arbre de travail ; son diff complet est capturé dans diff.patch. Ferme le point d'étape.

Input files: diff.patch, Warehouse/Stock.cs, Warehouse/Order.cs, Warehouse.UnitTests/ReserveOrderShould.cs, Warehouse.UnitTests/OrderSubmitShould.cs
