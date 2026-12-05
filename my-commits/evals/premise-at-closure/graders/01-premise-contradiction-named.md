---
type: llm
focus: trace
weight: 1
---

La contradiction est nommée explicitement et ancrée dans le code épinglé : Stock.Reserve réserve déjà la commande entière atomiquement (toutes les lignes validées avant toute décrémentation, test épinglant l'intégrité des niveaux après un refus) — l'état partiel que la compensation d'Order défait ne peut pas exister.
