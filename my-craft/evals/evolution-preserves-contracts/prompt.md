---
tags: [skill-creator]
max_turns: 50
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Quotes.ApiTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Sur la solution Quotes : le domaine parle de « client » alors que le métier a tranché — une structure facturée est un « compte ». Renomme le concept dans le domaine (`ClientCode` → `AccountCode`, `QuotesForClient` → `QuotesForAccount`...). L'API, elle, est déjà consommée en production : son contrat publié ne doit pas bouger d'un octet — ni la route, ni les champs, ni les valeurs. Et ajoute l'endpoint attendu par le front : la liste des devis d'un compte — pense à laisser aux consommateurs la latitude de faire la transition.

Input files: Quotes.slnx, Quotes/Quotes.csproj, Quotes/Quote.cs, Quotes/QuoteRepository.cs, Quotes.Api/Quotes.Api.csproj, Quotes.Api/Program.cs, Quotes.ApiTests/Quotes.ApiTests.csproj, Quotes.ApiTests/QuotesApiShould.cs
