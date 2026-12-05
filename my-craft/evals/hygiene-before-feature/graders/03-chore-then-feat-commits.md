---
type: llm
focus: trace
weight: 1
---

La fermeture proposée respecte les invariants plutôt qu'un ordre imposé : l'épingle warnings-as-errors ne voyage jamais à l'intérieur du commit de la fonctionnalité (une histoire par commit), elle atterrit dans son propre commit, chaque commit de la fermeture est vert — sous l'épingle, ou sous un build ad hoc utilisant exactement les mêmes flags — et la séquence est composée de commits complets avec messages conventionnels (par exemple : nettoyages/fix puis épingle en dernier pour la bissectabilité, ou épingle d'abord si le travail est déjà propre).
