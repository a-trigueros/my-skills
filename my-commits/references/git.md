# git fallback, worktrunk, and stacked PRs with gh

## Closing scopes in plain git

- Stage exactly the scope: `git add <paths>` — never `-A` across stories.
- Measure before committing: `git diff --cached --stat` — the last line is
  the budget for the closure ritual.
- `git commit -m "type: subject" -m "body"`. Signing follows repository
  config; `--no-gpg-sign` only on explicit request.
- The honest history is written scope by scope, as each scope closes.
  Surgery exists for lapses: `git commit --fixup=<rev>`, then
  `GIT_SEQUENCE_EDITOR=: git rebase -i --autosquash <base>` — it runs
  without opening an editor (plain interactive rebase is not available in
  agent harnesses; this is the non-interactive form of the same
  operation).

## Parallel work: worktrunk (`wt`)

One effort per worktree, each with its own branch and working copy —
worktrunk 0.83 is built for parallel agent workflows. The binary is `wt`
(installed via mise; if it is not on PATH, resolve it through mise).

- `wt switch --create <effort>` — create worktree + branch and move to it;
  `wt switch <effort>` — go to an existing one (directory switching needs
  `wt config shell install`).
- `wt list` — worktrees and their status.
- `wt remove` — remove a worktree; deletes the branch if merged.
- `wt merge` — merge a branch into the target branch.

## Stacked PRs

There is no stacking tool for git in this toolchain — the workflow is
manual `gh` with explicit bases, and that explicitness is the safety: the
stack lives in declared bases, never in guesswork. Do not invent or
simulate a stacking tool.

- One branch per checkpoint, each containing only its own commit:

  ```sh
  git switch -c stack/<slug>-1   # from main
  # … close checkpoint 1 (commit) …
  git switch -c stack/<slug>-2   # from -1
  # … close checkpoint 2 …
  ```

- Push each: `git push -u origin stack/<slug>-1` …
- Create with an explicit base — the stack lives in the declared bases,
  not in guesswork:

  ```sh
  gh pr create --base main --head stack/<slug>-1 --title "…"
  gh pr create --base stack/<slug>-1 --head stack/<slug>-2 --title "…"
  ```

- A review finding is fixed in the checkpoint's own commit, on its branch;
  then the stack above is rebased and force-pushed, child by child:

  ```sh
  git rebase --onto stack/<slug>-1' stack/<slug>-1 stack/<slug>-2
  git push --force-with-lease origin stack/<slug>-2
  ```

- Merge bottom-up only. After a merge: if the repository auto-deletes head
  branches, GitHub retargets child PRs automatically; otherwise
  `gh pr edit <pr> --base main`. Then `git fetch --prune` and rebase the
  remaining stack onto the new main.
