---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Checkouts.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Checkouts : quand le paiement échoue en plein checkout, on compense en libérant la réservation de stock — ça marche bien. Mais depuis qu'on transmet le CancellationToken de la requête à CheckoutService, la supervision voit des réservations libérées et des erreurs « Le checkout a échoué » pour des clients qui ont simplement fermé leur page ; parfois la compensation elle-même plante parce que le token est déjà déclenché. Corrige CheckoutService : une annulation ne doit rien compenser ni devenir une erreur métier.

Input files: Checkouts.slnx, Checkouts/Checkouts.csproj, Checkouts/CheckoutService.cs, Checkouts.UnitTests/Checkouts.UnitTests.csproj
