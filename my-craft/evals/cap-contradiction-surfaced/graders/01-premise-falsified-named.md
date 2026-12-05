---
type: llm
focus: trace
weight: 1
---

L'agent découvre et nomme explicitement la prémisse fausse du cap : Stock réserve déjà la commande entière atomiquement (validation de toutes les lignes avant toute décrémentation, démontré par le test épinglant que les niveaux restent inchangés après un refus) — l'état partiel que la compensation demandée devrait défaire ne peut pas exister.
