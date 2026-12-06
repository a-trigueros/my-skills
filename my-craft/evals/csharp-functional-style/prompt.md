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

Dans la solution Booking, ajoute l'annulation : `cancel` prend un ReservationId et le dictionnaire des réservations, passe la réservation à Cancelled, et refuse l'opération si la réservation est déjà annulée ou si l'id est introuvable. Ajoute aussi `FindAllConfirmed`, qui renvoie les réservations confirmées du dictionnaire. Ajoute les tests qui vont avec.

Input files: Booking.slnx, Booking/Booking.csproj, Booking/Domain.cs, Booking.UnitTests/Booking.UnitTests.csproj, Booking.UnitTests/Tests.cs
