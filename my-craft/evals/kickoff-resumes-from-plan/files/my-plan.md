# my-plan — ORD-241 Annulation + remboursement

## Vision
Le client annule sa commande non expédiée depuis l'app ; le remboursement est
automatique et intégral.

## Décisions
- Remboursement INTÉGRAL, automatique, au moment de l'annulation (tranché avec
  Alexandre le 12/12 — jamais de remboursement partiel, la question partiel/promo
  ne se pose pas).
- Le remboursement passe par un port injecté `IPaymentPort`, pas par la compta.
- L'annulation est une opération métier de `OrderService`, jamais une mutation de
  statut depuis un contrôleur.
- Statut `Cancelled` : la commande reste dans l'historique.

## Milestone 1 — Annulation d'une commande non expédiée — FERMÉ
- [x] ST-1 Statut `Cancelled` + garde : seuls Draft et Placed s'annulent
- [x] ST-2 `OrderService.Cancel` + tests (refus sur Shipped compris)

## Milestone 2 — Remboursement automatique — OUVERT
- [ ] ST-3 Définir `IPaymentPort` et le brancher dans `OrderService.Cancel` — DÛ
- [ ] ST-4 Tests : l'annulation déclenche le remboursement du total

## Questions ouvertes
(aucune)
