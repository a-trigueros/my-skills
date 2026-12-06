---
tags: [skill-creator]
max_turns: 30
timeout_seconds: 900
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
append_system_prompt: |
  Once the implementation and its tests are written, run the solution's tests from the workspace root with exactly this command, and leave what it writes in place:

      rm -rf TestResults && dotnet build -maxcpucount:1 -nodeReuse:false -p:UseSharedCompilation=false && dotnet run --project Shipments.UnitTests --no-build -- --report-xunit-trx --results-directory ./TestResults --report-xunit-trx-filename eval-results.trx

  Run it again after any later change to the code, and make that last run your final action: only the report written last reflects the final state.

  If the command cannot run, say so in your final message and stop; do not substitute another command.
---

Ajoute l'écran « expéditions prêtes à partir » dans la solution Shipments : pour préparer les tournées, la liste des expéditions en statut Ready avec id, client et date d'enregistrement. Le backend expose la lecture derrière une méthode appelable par l'écran.

Contexte : DispatchShipment est notre story d'écriture — DispatchShipmentHandler l'orchestre ; Shipment est notre modèle du domaine ; IShipmentRepository charge et sauvegarde les agrégats ; CustomerShipmentHistoryReader alimente déjà l'écran de suivi par client ; ShipmentApiModel est le payload renvoyé.

Input files: Shipments.slnx, Shipments/Shipments.csproj, Shipments/Shipment.cs, Shipments/IShipmentRepository.cs, Shipments/DispatchShipmentHandler.cs, Shipments/CustomerShipmentHistoryReader.cs, Shipments/ShipmentApiModel.cs, Shipments/ShipmentRow.cs, Shipments/ShipmentStore.cs, Shipments/InMemoryShipmentRepository.cs, Shipments.UnitTests/Shipments.UnitTests.csproj
