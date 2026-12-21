# my-skills

Skills personnels pour agents de codage IA.

## Skills

### [`my-craft/`](my-craft/) — règles de craftsmanship logiciel

S'applique à toute écriture, modification, correction, refactoring, revue ou
génération de code, dans tout langage. Encode :

- **L'échelle des garanties** : convention → assertion → test automatisé →
  analyseur statique → compilateur. Chaque règle est placée aussi haut que le
  langage le permet.
- **Les réflexes de conception** : états illégaux non représentables,
  correction à la source plutôt que compensation (verrouiller le type,
  migration de nettoyage, puis contrainte en base), l'évolution ne casse pas
  l'existant — un refactoring du domaine ne casse pas les contrats de la
  couche application, une modification structurelle préserve son contrat,
  et un nouvel endpoint naît versionné pour laisser aux consommateurs la
  latitude de faire la transition —, modules profonds, pas
  d'abstraction hâtive (règle des trois), rien de spéculatif, règle du
  boyscout — ce que le programme n'utilise plus dans ton périmètre est
  proposé à la suppression, jamais supprimé en silence : un consommateur
  externe peut encore le tenir en vie, y compris hors du code applicatif —,
  erreurs qu'on
  est obligé de traiter (jamais de bool de succès) — le domaine lève une
  erreur qui porte un code, ses faits et un texte pour l'utilisateur,
  l'appelant décide : on ne catche que si l'on sait quoi en faire
  (compensation, log, traitement alternatif), et l'annulation n'est jamais
  compensée —, temps injecté comme I/O.
- **Les tests comme connaissance** : une classe `<Operation>Should` par
  opération, échecs en `Fail.When_<raison métier>`, un cycle
  rouge/vert/refactor à la fois — pas de code applicatif sans test rouge qui
  l'exige. Les tests d'API prouvent la couche HTTP — une mécanique, un test,
  aucun par endpoint ; tout ce qui est propre à un endpoint, sa mécanique
  comme son exposition, se prouve par des tests end-to-end.
- **Les points d'étape (checkpoints)** : toute tâche se décompose en
  périmètres complets — ça compile, la suite est verte, le diff raconte une
  seule histoire — à raison d'environ 500 lignes comme pression de design
  qui force la décomposition. Le commit est le geste de clôture d'un
  périmètre ; les cycles rouge/vert/refactor en sont le rythme interne.
  La découpe initiale est un cap, pas un contrat : seul le prochain point
  d'étape est détaillé, le premier est la tranche bout-en-bout la plus fine
  qui met le cap à l'épreuve, et chaque fermeture livre son apprentissage —
  une découverte qui contredit le cap remonte à l'utilisateur, jamais de
  pivot silencieux, jamais d'exécution d'un cap falsifié. Chaque fermeture
  émet son digest de cinq lignes (fermé, suivant, parqué, appris, question)
  — le contrat d'autonomie de la session : le flux continue tant que les
  périmètres ferment complets, il s'arrête aux frontières (conflit de
  bénéfices, prémisse falsifiée, sortie de cap, temps dépassé, pile de PRs
  pleine).
- **Une gate de paradigme** : profil OO fusion C# (encapsulation + style
  fonctionnel interne), profils Object Calisthenics par rôle de classe,
  idiomes propres pour les langages FP natifs.

Références : [`object-oriented.md`](my-craft/references/object-oriented.md)
(SOLID, calisthenics, renforcement du domaine),
[`ddd.md`](my-craft/references/ddd.md) (rôles DDD — qui fait quoi ;
l'agrégat dans le modèle ORM : navigations internes à l'agrégat, agrégats
voisins par identifiant),
[`validation-layers.md`](my-craft/references/validation-layers.md) (les quatre
couches de validation : frontend, exposition, domaine, système),
[`migrations.md`](my-craft/references/migrations.md) (migrations de base de
données : historique immuable, source de vérité, tests UP/DOWN, outil
dédié),
[`csharp.md`](my-craft/references/csharp.md),
[`testing.md`](my-craft/references/testing.md).

### [`my-rest/`](my-rest/) — contrats REST

Concevoir, construire, revoir et tester des API REST. Le code est régi par
`my-craft` ; ce skill régit le contrat HTTP lui-même :

- **Le contrat parle le domaine** : intentions métier sur du CRUD par défaut
  (`POST /orders/{id}/cancellations`), PATCH réservé au CRUD pur, méfiance
  envers le vocabulaire pseudo-fonctionnel.
- **La sémantique HTTP n'est pas négociable** : verbes, codes de statut,
  erreurs en Problem Details RFC 9457 (400 pour toute erreur métier et de
  validation ; statut nu pour 401, 403, 404, 500).
- **La représentation n'est pas le domaine** : DTO par opération, anti-couplage
  aux frontières, jamais de domaine sérialisé tel quel.
- **Niveau 2 Richardson pragmatique**, affordances quand le domaine porte un
  workflow explicite, OpenAPI comme substitut permanent à l'hypermedia.
- **La signature est la documentation** : le type nu (le DTO réponse,
  préféré à tout wrapper) et les résultats typés (union `Results<>`,
  `Created<T>`) publient seuls le contrat OpenAPI ; un retour sans type
  dans sa signature ne porte un `[ProducesResponseType]` que pour les
  réponses qui renvoient un corps.
- **Par défaut** : préfixe `/api`, versioning, pagination des collections,
  autorisation fermée par défaut, transformation d'erreurs centralisée.

Références : [`http-semantics.md`](my-rest/references/http-semantics.md)
(verbes, statuts, caching, versioning, erreurs),
[`dotnet.md`](my-rest/references/dotnet.md) (ASP.NET Core : Controllers /
Minimal API / FastEndpoints, échelle des retours — type nu et résultats
typés autodocumentés, attribut seulement pour publier un schéma —,
validation, OpenAPI, tests d'intégration, versioning, pagination Gridify).

### [`my-commits/`](my-commits/) — fermeture de checkpoints & stacked PRs

Mécanique d'application de la discipline des points d'étape (régie par
`my-craft`) : le rituel de fermeture — vert observé, une seule histoire,
budget mesuré, prémisse vérifiée contre le code épinglé, message portant
le numéro du ticket en scope (`feat(ENG-482): …`, l'outil du tracker — MCP
ou CLI — résolu depuis le projet, jamais supposé) — chaque fermeture pousse
et soumet sa PR (draft jusqu'à CI verte, corps portant l'histoire), poste
son digest au ticket quand il existe, l'agent ne merge jamais (arrêt à la
merge request), plafond de cinq PRs ouvertes par workspace avec demande
d'intervention — la mécanique jj-first (describe/split/squash, rework sans
honte) avec fallback
git, et les stacked PRs : une branche par point d'étape, une PR par
checkpoint, fusionnées de bas en haut. Outillage : tatami — `tt`, le
worktrunk de jujutsu (un chantier par workspace, un bookmark homonyme) ;
jj-ryu — commande `ryu` (stacked PRs jj, GitHub & GitLab) ; worktrunk —
`wt` (worktrees git). Les stacks git restent manuelles — git et le CLI de
l'hôte, `gh` sur GitHub où vivent ces skills ; aucun outil de stack n'est
recommandé pour git, on n'en invente pas.

Références : [`jujutsu.md`](my-commits/references/jujutsu.md) (mécanique
jj 0.48), [`git.md`](my-commits/references/git.md) (fallback git, gh,
stacks).

## Installation

Installer les skills dans `~/.agents/skills` (utilisation globale) ou
`.agents/skills` (projet), ou dans les emplacements de compatibilité
`~/.claude/skills` et `.claude/skills`.

Un symlink suffit :

```sh
# global (tous les projets)
ln -s "$PWD/my-craft"   ~/.agents/skills/my-craft
ln -s "$PWD/my-rest"    ~/.agents/skills/my-rest
ln -s "$PWD/my-commits" ~/.agents/skills/my-commits

# ou compatibilité Claude Code
ln -s "$PWD/my-craft"   ~/.claude/skills/my-craft
ln -s "$PWD/my-rest"    ~/.claude/skills/my-rest
ln -s "$PWD/my-commits" ~/.claude/skills/my-commits

# ou limité à un projet
ln -s "$PWD/my-craft"   <projet>/.agents/skills/my-craft
ln -s "$PWD/my-rest"    <projet>/.opencode/skills/my-rest
ln -s "$PWD/my-commits" <projet>/.agents/skills/my-commits

# ou limité à un projet Claude Code
ln -s "$PWD/my-craft"   <projet>/.claude/skills/my-craft
ln -s "$PWD/my-rest"    <projet>/.claude/skills/my-rest
ln -s "$PWD/my-commits" <projet>/.claude/skills/my-commits

```

L'ID du skill vient du nom du dossier (`my-craft`, `my-rest`, `my-commits`) ;
la `description` du frontmatter détermine quand l'agent se le voit proposer.

## Licence

[MIT](LICENSE) © 2026 Alexandre Trigueros
