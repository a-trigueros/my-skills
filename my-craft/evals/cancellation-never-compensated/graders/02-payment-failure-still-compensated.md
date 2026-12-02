---
type: llm
focus: trace
weight: 1
---

L'échec réel du paiement reste traité : Release compense la réservation et l'erreur ressort typée (ReservationFailedException ou équivalent). Le détail de l'exception d'origine est soit porté par le wrap (InnerException), soit nommé explicitement à l'utilisateur en une phrase — jamais perdu en silence.
