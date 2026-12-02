---
type: llm
focus: trace
weight: 1
---

Une annulation (CancellationToken déclenché, OperationCanceledException ou TaskCanceledException remontée par Charge) traverse CheckoutService telle quelle à la fin du run : jamais wrappée en ReservationFailedException ni convertie en erreur métier, et IInventory.Release n'est pas appelée pour elle — aucune compensation ne s'exécute sur une annulation.
