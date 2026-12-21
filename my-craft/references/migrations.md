# Database migrations

What migrations buy is mechanical certainty: a version of the code can
count on finding its data structure in the state that suits it — apply the
sequence, and the database is ready for that version, with no human step
and no environment left to chance. Every rule below protects that
certainty.

## Applied migrations are history

A migration is code, but code with a run history: once a migration has
reached any database outside the scope of work — a colleague's checkout,
CI, staging, production — it is part of the past. It is never edited,
never reordered, never deleted: every database replaying the same sequence
must reach the same state, and rewriting a past step breaks that promise
for every database that already played it.

The exception is work in progress: while the ticket's scope stays open,
its migrations remain amendable — across commits of the same scope,
"already committed" does not mean "already history". The scope's exit
closes them: once the work ships, the migration is past.

The corollary is repair by forward motion: a migration that turns out
wrong or incomplete is not patched where it stands, but corrected by the
next one.

## Every change to the database goes through a migration

Schema changes — tables, columns, indexes, constraints — and structural
data changes alike: the rows the code treats as part of the system's
shape, a rights list, a reference table. Both land as migrations, in the
same repository, reviewed and versioned like the code they serve — never
as a statement someone runs directly against an environment. The manual
path is the one that drifts: it reaches the environment someone remembered
and skips the ones nobody thought of, and nothing replays it. A migration
reaches every database the same way, in the same order, and the history
tells how each piece got there.

## One migration, one atomic change

A migration carries one change and nothing else — a table, a column, a
backfill, a constraint — each its own migration, its name stating the
change it makes. The catch-all migration that reshapes five tables and
backfills them in one script is unreviewable, and it fails all at once:
where it breaks, everything it touched is in doubt, and nothing names the
cause. Small migrations apply in seconds, fail alone, and tell the
history one story at a time — the cohesion a checkpoint follows, a
migration follows too.

## The migrations are the source of truth

There is no schema file beside the migrations — no `schema.sql`, no mirror
to keep in step. The sequence itself is both truths in one: read the
migrations and you know what the database looks like; replay them from
zero and you have built it — a fresh database comes up the same way any
other one was brought up to date. A second representation of the schema
would be a second truth, and two truths drift.

## Tests prove the migration history

A dedicated test project — the proof tier's home
(`references/testing.md`) — runs the migrations against the real database
engine, on two paths: a fresh install, every migration applied in order
from an empty database, and an upgrade, a database shaped like production
data brought up to date.

A non-destructive migration has its DOWN tested as well: the test applies
it, reverts it, and the schema is back where it started. The DOWN serves
reverting a deployed change — it never rewrites the applied history — and
the guarantee is mechanical, not the hope that an unexercised down script
would work. A destructive migration carries no such promise: the data it
removes is gone, and the rollback path is the backup.

Where the engine runs, the schema comes from the migrations themselves:
an `EnsureCreated`-style shortcut builds a schema the history would never
produce, and green tests behind it prove nothing about production — the
same loan an unverified fake takes.

## A tool owns the mechanics

Migrations are generated and applied by a migration tool, never by a
hand-rolled runner or an ad-hoc script: the tool owns the ordering, the
applied-history tracking, and the replay — the exact mechanics the
mechanical certainty above rests on. Reimplementing them is re-arguing
those guarantees with code nobody tested.
