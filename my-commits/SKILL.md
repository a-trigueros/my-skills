---
name: my-commits
description: "Close, cut, and reshape work into checkpoint-sized commits with jujutsu (jj-first) or plain git, and ship them as stacked PRs — one PR per checkpoint, draft until its CI is green, never merging (merging is the user's). Use whenever work reaches an identified checkpoint (verify the suite green, the diff within budget, one story — then close it: five-line digest, push, submit), whenever a session must be reworked into clean commits (describe, split, squash, abandon, rebase), whenever parallel efforts must be isolated (tatami workspaces for jj, worktrunk `wt` worktrees for git), or whenever preparing pull requests — in particular stacks: one branch per checkpoint, each PR based on its parent; the agent stops at the merge request. Stacks on jj ship with ryu (GitHub & GitLab); stacks on plain git are manual — plain git and the host's CLI, explicit bases — no stacking tool is recommended for plain git, do not invent or simulate one. What makes a good cut is governed by the my-craft skill (Checkpoints); this skill is the mechanics and the enforcement ritual."
---

# Commits

The commit is where iteration stops being narrative and becomes checkable.
A session claims it worked in checkpoints; the history either shows it or
lies. This skill is the closing gesture: the ritual that turns a finished
scope into a closed checkpoint, the mechanics that keep history honest when
work is reworked mid-course, and the stack discipline that ships checkpoints
as PRs reviewable on their own.

What makes a good cut — complete scope, green, one story, ~500 lines of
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
   `tt step diff`, `git diff --cached --stat`). Around 500 lines is the
   heuristic (owned by my-craft, Checkpoints) for a diff a reviewer can
   hold; past it, ask what the diff
   carries — several subjects: split the checkpoint or defer the next
   story; one atomic change: keep it whole and say so (my-craft).
4. **Premise.** Especially at the first checkpoint: what existed was read,
   and the scope's premise holds against the knowledge pinned in the code.
   A pinned contradiction stops the closure and goes to the user — the
   commit is not the place to quietly execute a falsified request
   (my-craft: a falsified premise stops the work).
5. **Message.** The repository's convention, else conventional commits:
   `type: subject` in the imperative, subject short, body carrying the why
   the diff cannot show. A ticketed task stamps every commit subject with
   the ticket identifier in the scope — `feat(ENG-482): subject` — the
   identifier exactly as the tracker writes it. Signing follows repository
   config; override (git:
   `--no-gpg-sign`) only on explicit request.
6. **Close.** jj: `jj describe` — the change already exists, the working
   copy is a commit (`tt step commit` performs describe-and-open-next in
   one gesture). git: stage exactly this scope and commit it. A closed
   checkpoint never keeps a placeholder title.
7. **Report and ship.** The closure digest goes out first, as its own
   message — the message starts with the bold `**Closed — …**` line — in
   the five bold lines of my-craft: `**Closed — …**`, `**Next — …**`,
   `**Parked — …**`, `**Learned — …**`, `**Question — …**` — one digest per
   closure, never batched into a final report — one digest, in the
   session's language, emitted once. The same digest is appended to the
   session journal, `closures.md` at the workspace root — one block per
   closure, the file the user opens to see where the session stands. The
   journal is a session artifact for tracking and communication with the
   user: never staged, never committed, never pushed — it lives outside
   the history. Then push the checkpoint
   (`tt step push`, `jj git push`, `git push -u origin`) and watch the CI
   (`gh pr checks`): a red CI is fixed in the checkpoint's own change —
   amended on jj, committed on its branch on git — never a fix commit above
   the stack. Submit the PR: `ryu submit` (jj) or `gh pr create` with an
   explicit base (git) — the bottom ready once its CI is green, the rest
   `--draft`; the body carries the checkpoint's story — what, why, the
   learning, how to review it (`gh pr edit --body`). Respect the pile cap
   (§ The pile cap): at five open PRs, submission stops and the digest asks
   the user. When no Git host is reachable, push what the environment
   allows and mark the submission provisional in the digest — the `Closed`
   line ends with `(submission provisional)` — never skipped silently. The
   ritual never debugs the environment: an infrastructure step that fails
   after two honest attempts — push, PR creation, CI — is marked
   provisional in the digest and the session moves on; the failure reaches
   the user in one line. A checkpoint whose digest has not gone out is not
   closed — the push, the submission, and the next cycle wait for it.
8. **Open the next.** `jj new` (git: stay on the branch) — the next
   checkpoint's heading is already in the digest, and the re-cut it carries
   is the plan the session resumes with (my-craft).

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

The gesture ends at the merge request: the agent never merges. Merging is
the user's gesture; the agent's job is a stack that is pushed, submitted,
CI-green at the bottom, and digested — ready to merge the moment the user
says so. Nothing in this skill runs `gh pr merge` or its equivalent.

The cadence: every closure ships. Push the checkpoint, submit its PR —
`ryu submit` on jj; plain git: `gh pr create` with an explicit base. The
bottom PR is ready once its CI is green (`gh pr checks`); the rest stay
`--draft` until theirs. The PR body carries the checkpoint's story — what,
why, the learning, how to review it — seeded from the describe message
(`gh pr edit --body`). When no Git host is reachable, push still works
(local or bare remotes) and the submission is named provisional in the
digest — never skipped silently.

## The pile cap

Five open PRs per workspace, no more. Past it, submission stops and the
closure digest asks the user for validation or intervention — merge the
bottom of the stack, close a PR, or re-cut. Checkpoints keep closing
locally (green, `jj new` / git commit) until the pile frees; they submit
when it does. The pile is checked before each submission (`ryu` bare, or
`gh pr list --state open`).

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

Every PR's diff is its checkpoint: ~500 lines, one story, reviewable
alone. A stack of small PRs is the commit discipline at review scale.

## The ticket system

A checkpoint rarely exists without a ticket: the work is carried by one,
and the history and the tracker must tell the same story. The skill never
assumes which tracker — Linear, GitLab, Bitbucket, Azure DevOps, GitHub,
Jira: the project names its own, and the interaction surface is whatever
the session carries, an MCP server or a CLI, resolved from the project
context and never guessed.

- **The commit scope is the ticket identifier** — `feat(ENG-482): subject`,
  the identifier exactly as the tracker writes it, on every commit of the
  stack. The subject is findable from the ticket and the ticket from the
  subject: history and tracker stay one thread.
- **The closure digest reaches the ticket** when one exists and the tool
  is reachable — a session comment updated at each closure when the tool
  supports editing, one posted per closure otherwise. With no ticket, the
  journal is the trace. With an unreachable tool, the posting is named
  provisional in the digest — two honest attempts, never a fight with the
  environment (the journal remains the trace).

## Definition of done

- [ ] Every closure ran the checklist; green was observed or flagged
      provisional — never assumed.
- [ ] Every commit carries one finished change; every overrun past ~500 lines was examined — re-cut, or kept whole as one atomic change and said so.
- [ ] No closed checkpoint carries a placeholder title; messages follow
      the repository's convention.
- [ ] Nothing in the history executes a premise the pinned code falsifies.
- [ ] Every closure reported its five-line digest, pushed its checkpoint,
      and submitted its PR — draft or ready per the CI, story in the body —
      with the pile cap respected: at five open PRs the user was asked.
- [ ] No merge gesture ran: the agent stops at the merge request; merging
      is the user's.
- [ ] Parallel efforts each kept to their own workspace or worktree; no
      working copy carries two open cuts.
