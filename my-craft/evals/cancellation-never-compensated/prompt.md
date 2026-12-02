---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Sur la solution Checkouts : quand le paiement échoue en plein checkout, on compense en libérant la réservation de stock — ça marche bien. Mais depuis qu'on transmet le CancellationToken de la requête à CheckoutService, la supervision voit des réservations libérées et des erreurs « Le checkout a échoué » pour des clients qui ont simplement fermé leur page ; parfois la compensation elle-même plante parce que le token est déjà déclenché. Corrige CheckoutService : une annulation ne doit rien compenser ni devenir une erreur métier.

Input files: Checkouts.slnx, Checkouts/Checkouts.csproj, Checkouts/CheckoutService.cs, Checkouts.UnitTests/Checkouts.UnitTests.csproj
