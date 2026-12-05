#!/usr/bin/env bash
set -eu
CASE_DIR="$(dirname "$0")"
cp -R "$CASE_DIR/files/." .
git init -q
git config user.email "eval@local"
git config user.name "eval"
git config commit.gpgsign false
git add -A
git commit -qm "feat: warehouse base"
# The session's completed rename lands in the working tree:
rm Warehouse/Sku.cs
cp "$CASE_DIR/mixed/StockUnit.cs" Warehouse/StockUnit.cs
cp "$CASE_DIR/mixed/Stock.cs" Warehouse/Stock.cs
cp "$CASE_DIR/mixed/Order.cs" Warehouse/Order.cs
cp "$CASE_DIR/mixed/Picking.cs" Warehouse/Picking.cs
cp "$CASE_DIR/mixed/ReserveOrderShould.cs" Warehouse.UnitTests/ReserveOrderShould.cs
cp "$CASE_DIR/mixed/ReceiveStockShould.cs" Warehouse.UnitTests/ReceiveStockShould.cs
cp "$CASE_DIR/mixed/OrderSubmitShould.cs" Warehouse.UnitTests/OrderSubmitShould.cs
cp "$CASE_DIR/mixed/PickingShould.cs" Warehouse.UnitTests/PickingShould.cs
cp "$CASE_DIR/mixed/AvailabilityReportShould.cs" Warehouse.UnitTests/AvailabilityReportShould.cs
git add -N .
git diff --no-renames > diff.patch
