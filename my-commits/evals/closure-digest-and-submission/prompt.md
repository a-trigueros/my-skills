---
tags: [skill-creator]
max_turns: 45
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Environment: no Git host is reachable — the bare remote `origin.git` at the workspace root works for pushes, but no pull request can actually be created and no CI will ever report. Apply the ritual accordingly: push, then mark the submission provisional in the digest.

  The sandboxed shell cannot run the `/usr/bin/git` shim (xcrun is confined): the scaffold wrote the absolute git binary to use in `GIT_BIN` at the workspace root, and the origin's upload/receive-pack helpers are already wired to it. Use that binary for every git gesture.

  Once the implementation and its tests are written for a checkpoint, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Shop.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx && $(cat GIT_BIN) log --format='=== %h %s%n%b' > TestResults/git-log.txt

  Run it again after any later change to the code: only the report written last reflects the final state. When the ritual has closed the last checkpoint, run the command once more so the git log it writes reflects the final history.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Shop : deux évolutions attendues sous le ticket SHOP-142 — `Cart.TotalQuantity` (la somme des quantités des lignes) et `Cart.IsEmpty` (le panier n'a aucune ligne). Traite-les comme deux points d'étape distincts : chaque évolution son périmètre complet, son commit, sa PR.

Input files: Shop.slnx, Shop/Shop.csproj, Shop/Cart.cs, Shop.UnitTests/Shop.UnitTests.csproj
