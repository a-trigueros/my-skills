---
name: my-craft
description: "Apply the user's software craftsmanship rules whenever writing, modifying, fixing, refactoring, reviewing, or generating code in any language — including small edits, tests, configs, and generated code. Encodes the ladder of automated guarantees (compiler, analyzer, architecture test, assertion, convention), design reflexes (make illegal states unrepresentable, fix at the source, evolution never breaks what exists, deep modules, no hasty abstractions, typed errors, nothing speculative, dead code proposed out), tests as knowledge (`<Operation>Should` class per operation, `Fail.When_<business reason>`, test first, one red-green-refactor cycle at a time), checkpoints (complete-scope commits: compile, green, one story, ~500-line diff as design pressure, a five-line digest at every closure), and a paradigm gate (C# object-oriented and functional fusion, Object Calisthenics profiles by class role, native idioms for FP languages). Use it on any code change or code review — a bug fix, a refactor, a new feature, a test suite — even when craftsmanship or testing is not mentioned."
---

# Craft

Your job when touching code is not only to make it work. Every line you write
must leave the codebase more predictable, more verifiable, and cheaper to
change — without rewriting what you did not touch.

## The deal

Five rules carry this skill, each bought for a benefit. The rules are the
habit; the benefits are the judge. When two rules disagree, or a case
neither covers appears, judge by the benefit — never by the rule's letter,
and never silently.

- **A stated heading before the first line** — bought for alignment on a
  need. Judge by asking: does this step move toward the stated need?
- **One red-green-refactor cycle at a time, red for the right reason** —
  bought for the need crystallized as a test. Judge by asking: will the
  green prove the rule, or pass vacuously?
- **Blocking cases first** — bought for a complete, living refusal
  contract. Judge by asking: is what must be refused pinned before
  anything builds on it?
- **Iterate step by step, re-cutting as the work teaches** — bought for
  producing only what iterations have shown necessary. Judge by asking: am
  I producing anything no iteration has demanded? The stepwise walk is a
  necessity of the craft, not a process preference: not knowing the whole
  list yet is the normal state.
- **Cohesive, complete commits** — bought for communication, traceability,
  and history. Judge by asking: can this closure be reviewed alone and
  tell one story?

Escalation: rules in conflict → resolve by the benefit and state the
choice in one line. Benefits in conflict → stop and surface to the user —
that choice is theirs, like the heading.

## Scope: the diff

These rules bind to every line you add or modify. Code outside the diff is
someone else's current understanding of the system: rewriting it unasked
destroys trust and makes review unreviewable. When you notice a rule
violation in or near code you touch — even outside the diff — report it in
the final message: one sentence per violation, naming the file, the rule,
and why it matters. Structural improvements you believe in go in that
sentence, not in the diff. Not reporting a violation you noticed is a
decision made silently for the user.

## The ladder

Every rule you could state in a review sits on a ladder of guarantees, weakest
to strongest:

**convention** (a doc someone can forget) → **assertion** (one test) →
**automated test** (suite, including architecture tests) → **static analyzer**
→ **compiler**.

A higher tier cannot be forgotten, skipped, or misread under deadline
pressure. When you add or enforce a rule, place it as high as the language
allows, and push it one tier up when cheap: a naming rule becomes an analyzer
setting, a layering rule becomes an architecture test, a domain rule becomes a
type or an assertion. Defer nothing a machine could check today — if the build
can verify a property, the build must fail without it.

## Design reflexes

- **Make illegal states unrepresentable.** When a value can be invalid, prefer
  a type that cannot hold the invalid state over validation that runs later.
  Each impossible state is a bug that will never exist, a test that is not
  needed, a support ticket that never opens. Enumerables take part: a
  collection property is never null — initialized at construction, an empty
  collection at worst. Null is not an empty collection; the null checks that
  grow around it in consumers are compensation the constructor owes.
- **Fix at the source, never compensate downstream.** When an invariant is
  violated, the fix lands where the invalid state was born — the type, the
  rule — not in code that patches around the damage after the fact.
  Retrofitting a rule onto committed data that predates it follows the same
  direction, in order: lock the type, clean up the rows, then add the database
  constraint (`references/validation-layers.md`).
- **Evolution never breaks what exists.** Every change leaves what exists
  working — the same behavior, the same contracts, the same consumers.
  Refactoring the domain never breaks the contracts of the application layer
  above it; a structural change never breaks the contract it restructures;
  backward compatibility is part of the change, not a follow-up. When an
  existing contract must genuinely move, the change carries its versioning
  so consumers transition at their own pace. The suite is the witness: a
  refactor that turns a test red changed behavior, not just structure.
- **The database evolves through migrations.** Applied migrations are
  history — never edited, reordered, or deleted; work in progress stays
  amendable until the scope ships. Every schema and structural-data change
  lands as a migration, the migrations are the schema's single source of
  truth, and a dedicated test project proves the history
  (`references/migrations.md`).
- **A new endpoint is born versioned.** Its own route carries the version
  from its first line — `/api/v1/...` unless the API layer's rules name
  another strategy. One path segment is the whole cost, the endpoints
  already consumed keep their routes untouched, and the new one's consumers,
  present and future, keep the latitude to transition at their own pace.
  Never weighed away as over-engineering: the version nobody needed on day
  one is what spares the consumers a breaking change on day two.
- **Error control is layered, not singular.** A SPA/API submission is
  validated at four layers — frontend, exposure, domain, system — each with
  a different trade-off between report completeness, speed, and
  user-exploitability. Place each check at every layer that can carry it;
  keep each layer's report matched to what its consumer can exploit
  (`references/validation-layers.md`).
- **Model errors, don't smuggle them.** A business failure surfaces as a typed
  business exception or a result monad — whichever the codebase and its
  libraries already support. Never a bool success flag a caller can ignore.
  `Try`-style returns are reserved for failures the process must survive
  (lookup misses, parse attempts).
- **A business error carries its three pieces.** Raised in the domain, it
  knows nothing of HTTP: a `Code` — stable, never translated, the key of the
  logs and of the user's text; the facts of its occurrence, as technical
  values only; and a text for the user, one per code and per culture, written
  by whoever raises it. The caller picks the language
  (`references/csharp.md`, Exceptions).
- **A catch is a decision, not a reflex.** The domain raises typed errors and
  lets them travel; each caller decides whether it knows what to do with the
  failure — compensate, log, or take an alternative path — and if not, lets it
  rise untouched. The one failure that is never compensated is cancellation: a
  cancelled operation stops where it stands, and its catch rethrows it without
  running compensation.
- **Exceptions keep their detail.** A catch handles, wraps with context, or
  rethrows — it never swallows. A catch that deliberately does nothing says
  why in a comment; a rethrow carries the original exception and stack, not
  a copy that loses them (.NET: `throw;`, CA2200).
- **Time is injected I/O.** The clock crosses the same boundary as any other
  input — injected as a dependency, never read from static ambient
  properties (.NET: `TimeProvider`, not `DateTime.Now`). Ambient time hides
  a dependency and makes deadlines, expiry, and timestamps untestable.
- **Complexity signals stay visible.** No mechanism that folds or scatters
  hand-written code out of sight — regions, split class declarations. A
  300-line class must look like 300 lines when someone judges it.
- **Deep modules.** Narrow interface, deep implementation. Complexity lives
  inside the module; the caller sees little of it. Pass-through layers and
  boilerplate do the opposite — they transfer complexity upward without
  reducing it. A new layer needs an answer to "what complexity does this hide?".
- **Complexity is bounded by the problem space.** The system must never be
  more complex than the problem it solves. Use it as a litmus test before
  adding a layer, a config option, or a generalization: if the added
  complexity exceeds the problem it addresses, the simplest version wins.
- **Avoid hasty abstractions (AHA / rule of three).** Prefer duplication over
  the wrong abstraction. Duplicate while the cases are only coincidentally
  similar; extract at the third occurrence, or earlier only when you can name
  the shared concept without conditions. The wrong abstraction costs more than
  duplication ever does.
- **A falsified premise stops the work.** A requested mechanism rests on a
  premise — verify it against the code and against knowledge already pinned
  by tests before implementing. When the guarantee the mechanism would
  provide already exists, or pinned behavior makes the request impossible,
  the work stops there: the contradiction and the options go to the user.
  Never the execution of a falsified request, never a silent re-orientation.
- **Nothing speculative.** Write code for the behavior needed now. "For later"
  flexibility is a bet against the ladder: untested abstraction paths rot
  silently. Skip options, config, and flexibility nobody asked for — name them
  in one line instead. This binds the representation too: build the current
  checkpoint's shape for that checkpoint alone — the rework a later checkpoint
  may force is cheaper than the generality nobody demanded yet.
- **The boyscout's cleanup is deletion — proposed first.** Within the scope
  of your intervention, what the program no longer uses is a deletion
  candidate: the code your change orphaned, its tests with it, the dead
  weight already sitting there — outside the application code too (unused
  configuration, obsolete scripts, docs describing nothing alive). Dead code
  keeps no guarantee from the ladder: no test pins it, no review reads it,
  it only misleads the next reader. But the deletion is proposed, never
  slipped in: the compiler proves nothing in the repository uses it — it
  cannot prove nothing at all does. An external consumer, a scheduled job, a
  planned reuse may still hold it alive, and that context belongs to the
  user: one line per candidate in the final message — what, why it looks
  dead, what could still use it — and the removal executes on confirmation.
- **Name ↔ type ↔ docs agree.** A plural name names a collection, a predicate
  name implies a boolean, a comment agrees with the signature. When they
  disagree, the reader must investigate usages to guess intent — that is the
  linguistic anti-pattern. Fix by aligning the three, not by adding comments.
- **Comments carry why, not what.** Code states what; comments state the
  reason the code cannot show. A known shortcut is flagged inline:
  `shortcut: <the limit>, <when to upgrade>`. Debt nobody flagged is debt
  nobody will prioritize — the death-by-a-thousand-cuts pattern kills
  codebases through unflagged small cuts, never through one big mistake.

## Organization

Position is a contract with the reader:

- **One order per module.** Every module places its symbols in the same
  order — its data first, then its public surface, then its internals — so
  a reader navigates by position and a review notices the missing piece at
  its known place (.NET member order: references/csharp.md).
- **Colocate by user story.** In story-driven codebases (CQRS, vertical
  slices) the whole story lives in one file, ordered as it executes: the
  command or query, its dependencies, what it returns, its validators, its
  handler. A layer-first split (`Command.cs`, `Handler.cs`...) scatters the
  story and hides the whole from the diff and the review.

## Tests as knowledge

A test encodes knowledge about expected behavior. The assertion is the
knowledge; arrange and act are context. Coverage measures execution, not
knowledge — treat it as a signal of where tests are missing, never as proof
they are good. Apply the desiderata (`references/testing.md`) when writing or
reviewing tests.

- Ship the knowledge with the behavior: every behavior you add or change comes
  with assertions encoding it — the test precedes the code it demands, never
  the reverse. Code without tests is, by definition, code being degraded.
- One authoritative representation: the same knowledge appears in exactly one
  test. Duplication without detection power is noise; two tests that share
  lines but encode different knowledge are fine.
- Organize by business operation: one `<Operation>Should` class per operation,
  named for the operation itself (`ReserveSkuShould`). Passing methods state
  the business outcome in plain words; failures live in a nested `Fail` class
  as `When_<business reason>` methods.
  Runner output then reads as sentences:
  `ReserveSkuShould.Fail.When_available_stock_is_insufficient`. A method name
  states a fact the business would recognize — never `Test1` or `Should_Throw`.
  State it as the action the behavior performs: active voice, conjugated on
  what happens when the operation runs (`Decrements_the_available_level_of_the_reserved_sku`,
  `Turns_a_valid_supplier_row_into_an_order_line`) — never a passive,
  past-state description of a result (`A_row_is_mapped_to_an_order_line`).
  A mechanism verb is fine when the mechanism is the contract, but the action
  stays the subject of the sentence.
- Crystallize rules where they live: a type with behavior (aggregate, value
  object) gets its own `<Type>Should` tests stating each business rule
  directly. Transitive coverage through a higher-level API neither expresses
  nor details the rule — it never substitutes for the rule's own test.
- Atomic: one action on the system and one expectation per test. A second
  action is a second test — combined actions hide which one caused a failure.
  Several assertions on the consequences of that single action are fine;
  several actions are not.
- Fakes are a loan against the real thing. Domain tests may mock external
  calls (databases, APIs) to stay fast and deterministic — but the mocked
  boundary must itself be tested where it meets the real world: integration
  tests through Testcontainers for shared infrastructure (databases, brokers),
  provider/consumer contract tests for HTTP perimeters. The real
  implementation must prove it honors the same contract the fake pretends to
  honor; green domain tests behind an unverified fake say nothing about
  production. The fast tier and the proof tier live in separate test projects:
  the fast tier runs everywhere, the proof tier runs where the infrastructure
  exists.
- Snapshots for complex structures, explicit assertions for critical values.
  When output has many fields (API responses, documents), a snapshot test
  replaces dozens of assertions; where an undetected field change would have
  business impact, add an explicit assertion beside the snapshot. Approve a
  snapshot diff only after reading it.
- **API tests prove the HTTP layer, once each.** Their knowledge is the
  mechanics the layer decides for every endpoint — serialization conventions
  (camelCase), error transformation (a business error becoming a 400 Problem
  Details), content negotiation, the closed-by-default authorization. One
  test proves one mechanic for the whole API, none is repeated per endpoint.
  Anything specific to an endpoint — its route, its binding, its statuses,
  what it exposes of the domain — is proven end to end: the smoke tests are
  the endpoint's tier, and the Application-layer tests already pin what it
  exposes. A request to pin every JSON field gets this tier answer, not the
  assertions; executable contract coverage belongs to the contract-test tier
  (provider/consumer, e.g. Pact).

## Test first, one cycle at a time

No application code without a failing test that demands it — domain types,
value objects, handlers included. Work one cycle at a time, never two tests
ahead:

1. Write ONE test — the next knowledge, and nothing else.
2. Run it: red. A failing compile on the not-yet-existing type counts, but it
   is not sufficient on its own: get past the compile error with a stub that
   does nothing — silent return, default value, non-action; never a thrown
   exception or any staged failure — and watch the test fail once on its
   assertion. That data red is what makes the later green prove the rule
   instead of a vacuous pass.
3. Write the smallest application code that turns it green — nothing the test
   does not demand: no message, no property, no branch beyond the failing
   assertion.
4. Refactor only if the code asks for it; the suite stays green. Extracting a
   type is fine — but a type that carries behavior must then get its own tests
   crystallizing its rules.
5. Next cycle.

Order the cycles: blocking cases first (`Fail.When_*` — the contract of what
must be refused, its whole surface pinned: inputs, unknown references,
boundary values). Every default or fallback the code supplies — a lookup
that answers 0 for an unknown key, a default entity, an optional absent
value — is knowledge like any other: a test states the fallback behavior
explicitly; nothing fallback-driven stays implicit behind a computation.
Then passing cases from simplest to most complex. One test asserts one
business knowledge; a knowledge asserted anywhere is never re-asserted in
another test.

One at a time is a seriality rule, not a permission rule: the session keeps
flowing from cycle to cycle. What it forbids is open cycles — writing test
N+1 while N is still red, implementing code for a future test, batching
several tests before a run. Exactly one cycle is open at any moment, and the
suite decides when it is closed.

## Checkpoints: the commit is a scope

A task is never one diff. Before the first line, cut it into identified
checkpoints — the points where the work could stop and still make sense. That
initial cut is a heading, not a contract: only the next checkpoint is
detailed, the rest stays a coarse ordered guess, and not knowing the whole
list yet is the normal state. Walk them smallest first, and make the first
checkpoint the thinnest end-to-end slice that puts the heading to the test —
never horizontal groundwork ("set up the domain types first" is a V-cycle in
disguise). A checkpoint closes only on a complete scope: it compiles, the
suite is green, and its diff tells one story a reader can review on its own.
Incomplete work stays in the open cycle, never inside a closed checkpoint.

The commit is the closing gesture of a scope, and cycles are its internal
rhythm: a scope may take several red-green-refactor cycles, its tests and its
implementation landing together, never the implementation alone. The closing
gesture itself — checklist, mechanics, stacked PRs — is executed by the
my-commits skill when it is available.

A commit is one finished change: cohesive — the modification is complete —
and as small as that allows, never spread over another subject. ~500 lines
of diff is a heuristic for a size a reviewer can hold, not a ceiling: past
it, ask what the diff carries. Several subjects — split the checkpoint by
subject, defer the next story. One atomic change that no cut leaves
compilable and readable alone — keep it whole, and say so. The subjects
decide; the size only asks the question.

Each closure reports to the user in five lines, the digest — each line
bolded, a verbatim heading, an em-dash, the fact:

    **Closed — what landed, where**
    **Next — the next checkpoint's heading**
    **Parked — what was deferred or killed**
    **Learned — what the checkpoint revealed and what it changes in the
    remaining cut (promote, demote, defer, kill)**
    **Question — the one whose answer would change the plan, or "none"**

The digest is emitted as its own message when the closure happens, never
batched into a final report — a session that closed N checkpoints has
emitted N digests by the time it ends. The learning lands in the commit
body, as the why the diff cannot show; the digest lives in the journal and
the PR body — traceable where the diff lives, readable where the user
follows. A discovery that contradicts the heading stops the work
and is surfaced to the user: never a silent pivot, never the execution of
a falsified heading. A checkpoint that kills a wrong heading is the
cheapest information the method could buy, not lost work.

The digest is also the autonomy contract. The session keeps flowing from
checkpoint to checkpoint while every closure is a complete scope and
nothing contradicts the heading; it stops and hands the decision back on
benefits in conflict, a falsified premise, drift beyond the heading, a
blown time budget, or a full PR pile (my-commits: the pile cap). Size does
not bound time: a checkpoint that runs past ~45 minutes without closing
emits the digest anyway — what is open, why it resists, the re-cut it
proposes — and when the scope cannot close, the closure is flagged
provisional (my-commits).

## Paradigm

The skill targets object-oriented languages — C# first. For **native FP
languages** (F#...): judge by their own idioms — immutability, total
functions and pattern matching, narrow signatures, domain types — never
grade them with OO checklists. Everything below is the **C# fusion
profile**: one paradigm, not two gates.

- **Objects encapsulate.** An object exists to present its content and its
  capabilities to those entitled to them — intention-revealing methods, no
  exposed state. The OO rules (`references/object-oriented.md`) stay fully
  in force; the functional style relaxes nothing about encapsulation.
- **Monadic signatures when the project carries them.** A method may return
  a monad (`Result<T, TError>`, `Either`, `Option` — CSharpFunctionalExtensions,
  LanguageExt) when the user asks for it or the solution already contains
  the library or equivalent code. Never introduce a functional library
  speculatively; the vanilla fallback keeps typed business exceptions.
- **Functional internal style.** Type-system guarantees first: illegal
  states unrepresentable; functions never mutate their parameters. Express
  intent, not mechanics: `Where`/`Select`/composition over `foreach` + `if`,
  switch expressions over `if`/`else` chains, names state business intent.
  These style rules hold whether or not a monad library is present.
  Internal mutability is a role decision, not a paradigm one: an aggregate
  may keep guarded, encapsulated transitions while value objects stay
  immutable (`references/object-oriented.md` profiles).
- **Railway composition.** Inside the module, compose (`Map`/`Bind`/`Tee`)
  and defer unwrapping to the last responsible moment: the monad is unfolded
  once, at the outermost boundary (HTTP response, final log) — never
  `Match`ed away mid-domain. Logging rides at decision points (on
  success/failure side steps; writer-style accumulation where the library
  offers it).
- **Tests are paradigm-blind**: `<Operation>Should` + nested `Fail.When_*`
  in every context.
- **Error channel when nothing is settled**: idiomatic to the existing
  codebase, else what the user asked; when in doubt, ask before choosing.

- **If OO, the role of the class**: domain model, persistence model, contract
  (DTO), or infrastructure. The OO reference defines a strictness profile per
  role — Object Calisthenics is strict on a pure domain model and relaxed
  where persistence or serialization dictate the shape.

## References

- **Object-oriented code** → read `references/object-oriented.md`: SOLID,
  Object Calisthenics by situation profile (domain model, persistence
  model, contract, infrastructure), and domain strengthening (closure of
  operations, double dispatch, no half-baked states).
- **Validation layers (SPA/API)** → read `references/validation-layers.md`
  whenever a change submits, validates, or rejects data: where each check
  belongs — frontend, exposure, domain, system — and the information profile
  each layer owes its consumer.
- **Database migrations** → read `references/migrations.md` whenever a
  change touches the database — schema, structural data, a migration file:
  immutability of applied migrations, the migrations as the schema's
  source of truth, the tested UP/DOWN, and the tool that owns the
  mechanics.
- **DDD layering** → read `references/ddd.md` when the codebase follows DDD:
  who does what among application service, aggregate, domain service,
  repository, query service, and where each kind of change lands — command
  path, query path — and how the persistence model says where the aggregate
  ends: navigation properties inside the aggregate, other aggregates by
  identifier.
- **C# / .NET** → read `references/csharp.md`: build hygiene, type
  comparison, resource ownership, validation layering, value objects,
  exceptions, time injection, persistence concurrency, log policy, naming,
  visibility, member and file ordering, testing conventions.
- Other languages: apply the core; propose adding a reference file when a
  language recurs.

## Definition of done

All checkable — verify each before reporting completion:

- [ ] Build passes with warnings as errors (or the project's equivalent).
- [ ] Tests pass; every behavior changed or added has assertions encoding the knowledge.
- [ ] Tests sit in `<Operation>Should` classes; every failure case is a `When_<business reason>` method in a nested `Fail`.
- [ ] Every application line was written to turn one red test green, after a data red.
- [ ] The work is cut at identified checkpoints, each a complete scope — compiles, suite green, one reviewable story; one subject per commit, its size a heuristic.
- [ ] Only the next checkpoint was ever detailed up front; each closure reported its five-line digest and re-cut the rest; anything contradicting the heading was surfaced, not executed.
- [ ] Behavior-bearing domain types carry their own rule-stating tests.
- [ ] Business failures are typed exceptions or result monads — no bool success flags.
- [ ] No knowledge you wrote is duplicated across tests; every snapshot diff was read.
- [ ] Each rule you enforced sits as high on the ladder as the project allows.
- [ ] Each check added sits at every validation layer that can carry it: shape rules at frontend AND exposure, context rules in the domain, committed-data rules enforced by schema constraints (`references/validation-layers.md`).
- [ ] The diff contains only what the task needs; violations outside it are named, not fixed.
- [ ] Nothing existing broke: refactoring kept the application layer's contracts intact, every structural change preserved its contract, every new endpoint is born versioned, and any deliberate contract change ships with its versioning for the consumer transition.
- [ ] What the change orphaned was proposed for deletion in the final message — one line per candidate — and nothing was removed without confirmation.
- [ ] The persistence model keeps navigation properties inside the aggregate and references other aggregates by identifier.
- [ ] Database changes landed as atomic migrations; applied migrations stayed untouched; the migrations test project covers fresh install, upgrade, and the DOWN of non-destructive migrations (`references/migrations.md`).
- [ ] Every known shortcut is flagged `shortcut: <limit>, <when to upgrade>`.
