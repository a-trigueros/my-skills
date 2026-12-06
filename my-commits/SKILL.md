---
name: my-commits
description: "Close, cut, and reshape work into checkpoint-sized commits with jujutsu (jj-first) or plain git, and ship them as stacked PRs — one PR per checkpoint. Use whenever work reaches an identified checkpoint (verify the suite green, the diff within budget, one story — then close it), whenever a session must be reworked into clean commits (describe, split, squash, abandon, rebase), whenever parallel efforts must be isolated (tatami workspaces for jj, worktrunk `wt` worktrees for git), or whenever preparing pull requests — in particular stacks: one branch per checkpoint, each PR based on its parent, merged bottom-up. Stacks on jj ship with ryu (GitHub & GitLab); stacks on plain git are manual — plain git and the host's CLI, explicit bases — no stacking tool is recommended for plain git, do not invent or simulate one. What makes a good cut is governed by the my-craft skill (Checkpoints); this skill is the mechanics and the enforcement ritual."
---

# Commits

The commit is where iteration stops being narrative and becomes checkable.
A session claims it worked in checkpoints; the history either shows it or
lies. This skill is the closing gesture: the ritual that turns a finished
scope into a closed checkpoint, the mechanics that keep history honest when
work is reworked mid-course, and the stack discipline that ships checkpoints
as PRs reviewable on their own.

What makes a good cut — complete scope, green, one story, ~250 lines of
diff as design pressure, smallest first — is defined by the my-craft skill
(Checkpoints). This skill enforces it at the moment of closing, which is
the only moment enforcement exists.

## The closure ritual

Every checkpoint closes through the same checklist, in order. No step is
assumed — each is verified against the machine or the diff, never against
the memory of having done it.

1. **Green, observed.** The suite ran and passed — build with warnings as
   errors, tests green. If no shell is available in the session, say so and
   mark the closure provisional; never report a green that was not seen.
2. **One story.** Read the diff as a reviewer who sees nothing else: one
   complete scope, tests and implementation together, no stray hunk from
   another story.
3. **Budget.** Measure the total diff (`jj diff -r @ --stat`,
   `tt step diff`, `git diff --cached --stat`). Around 250 lines is the
   heuristic for a diff a reviewer can hold; past it, ask what the diff
   carries — several subjects: split the checkpoint or defer the next
   story; one atomic change: keep it whole and say so (my-craft).
4. **Premise.** Especially at the first checkpoint: what existed was read,
   and the scope's premise holds against the knowledge pinned in the code.
   A pinned contradiction stops the closure and goes to the user — the
   commit is not the place to quietly execute a falsified request
   (my-craft: a falsified premise stops the work).
5. **Message.** The repository's convention, else conventional commits:
   `type: subject` in the imperative, subject short, body carrying the why
   the diff cannot show. Signing follows repository config; override (git:
   `--no-gpg-sign`) only on explicit request.
6. **Close.** jj: `jj describe` — the change already exists, the working
   copy is a commit (`tt step commit` performs describe-and-open-next in
   one gesture). git: stage exactly this scope and commit it. A closed
   checkpoint never keeps a placeholder title.
7. **Open the next.** `jj new` (git: stay on the branch) and record what
   the closure learned and what it changes in the remaining cut — promote,
   demote, defer, kill (my-craft).

## jj first, git fallback

jj is the default tool because its model is the discipline: the working
copy is already a commit, amending is the normal act, and rewriting is
safe — rework costs almost nothing, so there is no excuse for a history
that hides it. Describe early and re-describe as the scope clarifies; split
a change that carries two stories; squash a fix into the scope it belongs
to (`references/jujutsu.md`).

In plain-git repositories the same discipline holds with different
mechanics: commit each scope as it closes. Do not accumulate a session and
surgically split it later — surgery exists (`--fixup` + autosquash), but
the honest history is the one written scope by scope
(`references/git.md`).

Parallel efforts get one workspace each, so two open cuts never pollute
each other's working copy: tatami (`tt`) for jj — the worktrunk of
jujutsu: a workspace per effort, its namesake bookmark, integration with
`tt merge` — and worktrunk (`wt`) for git (a worktree per effort,
`wt switch --create`, `wt merge`). Spike and main line live side by side,
each with its own green.

## Stacked PRs

A stack is the cut, shipped: one branch per checkpoint, each PR based on
its parent, merged bottom-up. The PR boundary is the checkpoint boundary —
a PR that cannot be reviewed alone is a cut that was wrong.

On jj, the stack ships with ryu: track the checkpoints' bookmarks
(`ryu track -a`), submit the stack (`ryu submit`, `--upto` for a partial
stack, `--dry-run` to preview), and after the bottom merges, `ryu sync`
realigns the rest. ryu derives each PR's base from the stack order — the
bookmarks must tell the truth about the cut (`references/jujutsu.md`).

On plain git no stacking tool is recommended — the workflow is manual:
plain git and the host's CLI. gh on GitHub is the worked example, since
that is where these skills live; the discipline is the same on GitLab,
Azure DevOps or Bitbucket. It stays honest by explicit bases: one branch
per checkpoint, each PR created with its base declared (`gh pr create
--base <parent> --head <branch>`), merge bottom-up, retarget the children
(`gh pr edit <pr> --base main`; automatic when GitHub auto-deletes head
branches), rebase and `--force-with-lease` the rest (`references/git.md`).
Do not invent or simulate a stacking tool for git.

Every PR's diff is its checkpoint: ~250 lines, one story, reviewable
alone. A stack of small PRs is the commit discipline at review scale.

## Definition of done

- [ ] Every closure ran the checklist; green was observed or flagged
      provisional — never assumed.
- [ ] Every commit carries one finished change; every overrun past ~250 lines was examined — re-cut, or kept whole as one atomic change and said so.
- [ ] No closed checkpoint carries a placeholder title; messages follow
      the repository's convention.
- [ ] Nothing in the history executes a premise the pinned code falsifies.
- [ ] The stack, when shipped: one PR per checkpoint, bases declared (ryu
      on jj, explicit `--base` on git), merged bottom-up, children
      retargeted (`ryu sync` / `gh pr edit`).
- [ ] Parallel efforts each kept to their own workspace or worktree; no
      working copy carries two open cuts.
