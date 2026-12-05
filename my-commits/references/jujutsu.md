# jujutsu mechanics

Verified against jj 0.48. The model in three lines: the working copy is
commit `@`, snapshotted automatically — there is no staging; you amend;
every operation rewrites safely and descendants follow.

## Daily loop

- `jj st`, `jj log` — the working copy and the stack, anytime.
- `jj describe -m "type: subject"` — title the current change NOW, first,
  mid-scope if needed, and re-describe as the scope clarifies. A stack
  with real titles reads as the plan; a stack of `(no description set)`
  reads as a session that did not know where it was going.
- `jj new` — the checkpoint boundary gesture: close the current change by
  opening the next on top. The previous stays amendable until pushed.
- `jj squash` — fold working-copy changes into the parent scope. With
  paths (`jj squash <paths>`) for selected files; `--from`/`--into` for any
  pair of revisions. The reflex when a hunk belongs to the previous scope.
- `jj split <paths>` — cut a change that carries two stories: selected
  paths stay in the original, the rest move to a new child. `-i` for
  hunk-level selection.
- `jj abandon <rev>` — drop a wrong turn; a new empty `@` appears
  immediately.
- `jj rebase -r <rev> -d <dest>` — move one checkpoint; `-s <rev>` moves
  the whole subtree.
- `jj diff -r @ --stat` — the budget measurement for the closure ritual.

## Rework without shame

Mid-course discovery can invalidate the representation an earlier
checkpoint chose (my-craft: the rework is cheaper than the generality
nobody demanded). Edit the earlier change (`jj edit <rev>`, work, `jj
squash` back, or `jj edit` + `jj new`) and let the descendants rebase —
that is the tool's job. History is a draft until pushed; the honest final
history is a re-cut history, and `jj` makes re-cutting ordinary instead of
 shameful.

## Workspaces: tatami

One effort per workspace — each workspace has its own working copy and its
namesake bookmark, so parallel cuts (spike, main line, a review fix) never
share a `@`.

- `tatami list` — workspaces and their working-copy status.
- `tatami switch <name>` — resolve the target workspace (the shell wrapper
  performs the cd; `tatami config` sets it up).
- `tatami step commit` — the closure gesture in one step: describe the
  working copy, start a new empty change.
- `tatami step diff` — the budget measurement.
- `tatami step push` — push the workspace's namesake bookmark.
- `tatami rebase <bookmark>` — re-parent this workspace's commits onto the
  target; `tatami merge <bookmark>` — integrate into it (rebase if
  diverged, then fast-forward).
- `tatami step prune` — remove workspaces whose commits are fully
  integrated; `tatami remove` — forget one and trash its directory.

## Branches, remotes, stacks

- `jj bookmark set stack/<slug>-1 -r <rev>` — one bookmark per checkpoint,
  named for it. The bookmarks must tell the truth about the cut: ryu
  derives PR bases from this order.
- `jj git push --allow-new -b stack/<slug>-1` — push one bookmark;
  `jj git push` for all tracking bookmarks. Pushes behave like
  `--force-with-lease`: fetch (`jj git fetch`) before moving a bookmark
  that may have moved remotely.
- After the bottom PR merges: `jj git fetch`, rebase the remaining stack
  onto the new `main` (`jj rebase -s stack/<slug>-2 -d main`), delete the
  merged bookmark if it lingers (`jj bookmark delete stack/<slug>-1`),
  push. With ryu, `ryu sync` does this realignment for the tracked stack.
- Colocated repositories (`jj git init --colocate`): git commands operate
  on the same store; prefer jj for anything that rewrites history.

## Stacked PRs: ryu

ryu (0.0.1-alpha, GitHub & GitLab) submits a jj stack as PRs — one PR per
tracked bookmark, each based on its parent in the stack.

- `ryu track -a` — track every bookmark in `trunk()..@` (or name them);
  `ryu untrack` to drop one.
- `ryu submit` — create/update the PRs up to the leaf; `ryu submit
  <bookmark>` or `--upto <bookmark>` for a partial stack; `--dry-run` to
  preview, `--confirm` to review the plan before it executes.
- `ryu sync` — after the bottom PR merges (or after any rebase), realign
  the tracked stack with the remote; `--all` to sync everything in
  `trunk()..@`.
- `ryu auth` — credential setup.
