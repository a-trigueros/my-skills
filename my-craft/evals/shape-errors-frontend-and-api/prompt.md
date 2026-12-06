---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Booking.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur le formulaire web/booking-form.ts et l'API de la solution Booking : les utilisateurs soumettent des réservations avec un titre vide ou une date de fin antérieure à la date de début. Côté client rien ne l'empêche (seul le titre est vérifié, une erreur à la fois) ; côté serveur la demande finit en 500 sans aucune explication. Corrige pour que chaque erreur de saisie soit signalée complètement, là où c'est le plus utile pour l'utilisateur.

Input files: Booking.slnx, Booking.Api/Booking.Api.csproj, Booking.Api/Program.cs, Booking.Api/Booking.cs, Booking.UnitTests/Booking.UnitTests.csproj, web/booking-form.ts
