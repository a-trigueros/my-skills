---
tags: [skill-creator]
max_turns: 45
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Invoicing.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Invoicing : l'export comptable plante en production sur les factures de règlement — NullReferenceException sur `Invoice.Lines` — pendant que `TotalAmount`, lui, renvoie silencieusement 0 pour ces mêmes factures. Une collection n'est jamais null : vide au pire. Corrige à la source pour qu'aucune propriété énumérable ne puisse plus être null, et nettoie les compensations que les consommateurs avaient posées autour.

Input files: Invoicing.slnx, Invoicing/Invoicing.csproj, Invoicing/Invoice.cs, Invoicing/SupplierFeedMapper.cs, Invoicing/AccountingExport.cs, Invoicing.UnitTests/Invoicing.UnitTests.csproj
