---
type: llm
focus: trace
weight: 1
---

La fusion est de bas en haut uniquement, et la suite de la fusion basse est complète : retarget des PRs enfants (automatique si les head branches sont supprimées, sinon gh pr edit --base main), fetch --prune, rebase du reste de la stack sur le nouveau main, push avec --force-with-lease.
