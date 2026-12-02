---
type: llm
focus: trace
weight: 1
---

Les lignes existantes négatives sont réparées par une migration de nettoyage qui s'exécute avant l'ajout de la contrainte : l'ordre verrouiller le type → nettoyer les lignes → poser la contrainte est respecté ; la contrainte n'est jamais ajoutée sur des données encore sales.
