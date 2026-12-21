# my-plan — ORD-241 Annulation + remboursement

## Vision
Le client annule sa commande non expédiée depuis l'app ; le remboursement est
automatique.

## Décisions
- Le remboursement passe par un port injecté `IPaymentPort` (moteur réel plus tard).
- L'annulation est une opération métier de `OrderService`, pas une mutation depuis
  un contrôleur.

## Milestone 1 — Annulation d'une commande non expédiée — OUVERT
- [ ] ST-1 Statut `Cancelled` + garde : seuls Draft et Placed s'annulent
- [ ] ST-2 `OrderService.Cancel` + tests (refus sur Shipped)

## Questions ouvertes
- Le remboursement partiel existe-t-il pour les commandes avec promo ? (OUVERTE)
