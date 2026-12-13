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

## Workspaces: tatami (`tt`)

Tatami is the worktrunk of jujutsu — one workspace per effort, each paired
with its namesake bookmark, created under `.wt/<name>` by default, so
parallel cuts (spike, main line, a review fix) never share a `@`. The `tt`
shell wrapper (installed with `tatami config shell init zsh|bash`)
performs the directory switch for `switch`/`merge` and passes everything
else through; outside an interactive shell, `tatami <command>` is
equivalent.

- `tt list` — workspaces and their jj status.
- `tt switch -c <effort>` — create the workspace and its bookmark, and
  move there; `tt switch <effort>` to go to one, `tt switch -` to toggle
  back.
- `tt step commit` — the closure gesture in one step: describe the working
  copy, start a new empty change.
- `tt step diff` — the budget measurement.
- `tt step push` — push the workspace's namesake bookmark.
- `tt rebase <bookmark>` — re-parent this workspace's commits onto the
  target; `tt merge <bookmark>` — integrate into it: rebase if diverged,
  then fast-forward.
- `tt remove` — forget the workspace, trash its directory (soft delete,
  with retention), and delete the namesake bookmark (`--keep-bookmark` to
  keep it); `tt step prune` — remove workspaces whose commits are fully
  integrated.

Docs: https://github.com/a-trigueros/tatami

## Branches, remotes, stacks

- `jj bookmark set stack/<slug>-1 -r <rev>` — one bookmark per checkpoint,
  named for it. The bookmarks must tell the truth about the cut: ryu
  derives PR bases from this order.
- `jj git push -b stack/<slug>-1` — push one bookmark, creating it on the
  remote when it is new; `jj git push` for all tracking bookmarks. Pushes
  behave like `--force-with-lease`: fetch (`jj git fetch`) before moving a
  bookmark that may have moved remotely.
- After the bottom PR merges: `jj git fetch`, rebase the remaining stack
  onto the new `main` (`jj rebase -s stack/<slug>-2 -d main`), delete the
  merged bookmark if it lingers (`jj bookmark delete stack/<slug>-1`),
  push. With ryu, `ryu sync` realigns the tracked stack (or `jj rebase -d
  main` + `ryu submit`, per the docs).
- Colocated repositories (`jj git init --colocate`): git commands operate
  on the same store; prefer jj for anything that rewrites history.

## Stacked PRs: ryu (jj-ryu)

ryu brings the stacked-diff workflow to jj — GitHub and GitLab. Each
tracked bookmark becomes a PR based on the bookmark below it, the bottom
targeting `trunk()`: the bookmarks must tell the truth about the cut.
Stacks must be linear — a merge commit in `trunk()..@` is rebased into a
linear stack first.

- `ryu` (bare) — display the stack between trunk and the working copy with
  its sync state (`*` synced, `^` needs push).
- `ryu track -a` — track every bookmark in `trunk()..@` (or name them).
  Tracking is explicit and stored per workspace; untracked bookmarks are
  skipped at submit with a warning. `ryu untrack` to drop one.
- `ryu submit` — push the tracked bookmarks, create the missing PRs,
  update the bases, add the stack navigation comments. `--upto <bookmark>`
  for a partial stack, `--only <bookmark>` for exactly one,
  `--dry-run` to preview, `--confirm` to review the plan before it
  executes, `--draft`/`--publish` for visibility.
- After the bottom PR merges: `ryu sync` (fetch and realign the tracked
  stack) — or the manual equivalent from the docs: `jj rebase -d main`,
  then `ryu submit` again.
- `ryu auth github test` — verify credentials (GitHub: `gh auth token` or
  `GITHUB_TOKEN`; GitLab: `glab` or `GITLAB_TOKEN`).

The cadence: every closure pushes (`tt step push`) and submits. The bottom
PR is ready once its CI is green (`gh pr checks`); the rest stay `--draft`
until theirs. The PR body carries the checkpoint's story — what, why, the
learning, how to review it (`gh pr edit --body`). `gh pr merge` is not in
this toolchain: the agent never merges — merging is the user's. Past five
open PRs on the workspace, submission stops and the digest asks the user
(my-commits: the pile cap). When no Git host is reachable, push what the
environment allows and mark the submission provisional in the digest.

Docs: https://github.com/dmmulroy/jj-ryu
