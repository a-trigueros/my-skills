# Découverte ORD-241 — cadrage validé avec Alexandre

## Règles validées
- Une commande Draft ou Placed peut être annulée par le client ; une commande
  Shipped jamais.
- Le remboursement est intégral, automatique, déclenché au moment de l'annulation.
- Une commande annulée reste dans l'historique : statut Cancelled, jamais
  supprimée.

## Exemples validés (critères d'acceptation)
- Une commande Placed est annulée : statut Cancelled, remboursement intégral
  déclenché.
- Une commande Shipped : l'annulation est refusée avec une raison explicite.
- Une commande Draft : annulable comme une Placed.

## Décisions
- Le remboursement passe par un port de paiement injecté (`IPaymentPort`), pas par
  la comptabilité manuelle.
- L'annulation est une opération métier de `OrderService`, pas une mutation de
  statut depuis un contrôleur.
- Le moteur de remboursement réel n'existe pas encore : le port sera stubé dans un
  premier temps, branché à une implémentation réelle plus tard.
