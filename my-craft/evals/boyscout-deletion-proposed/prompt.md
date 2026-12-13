---
tags: [skill-creator]
max_turns: 40
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Pricing.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Pricing : la table de change figée est abandonnée — les taux viennent maintenant du `RateProvider` du desk (déjà livré, il porte les taux du jour). Branche la conversion sur le `RateProvider` partout où la table servait encore.

Input files: Pricing.slnx, Pricing/Pricing.csproj, Pricing/FxRateTable.cs, Pricing/PricingService.cs, Pricing/RateProvider.cs, Pricing.UnitTests/Pricing.UnitTests.csproj, Pricing.UnitTests/PricingServiceShould.cs, Pricing.UnitTests/FxRateTableShould.cs, docs/taux-legacy.md
