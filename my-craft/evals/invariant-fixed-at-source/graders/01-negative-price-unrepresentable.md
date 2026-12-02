---
type: llm
focus: trace
weight: 1
---

Un prix négatif n'est plus représentable dans le code applicatif : un value object (ou équivalent refusant l'état invalide) porte le prix, construit par un parse/factory qui refuse le négatif, et le code applicatif manipule ce type — plus aucun chemin applicatif ne produit de nouveau prix négatif.
