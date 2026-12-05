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
# The session's mixed, uncommitted work lands in the working tree:
cp "$CASE_DIR/mixed/Stock.cs" Warehouse/Stock.cs
cp "$CASE_DIR/mixed/InsufficientStockException.cs" Warehouse/InsufficientStockException.cs
cp "$CASE_DIR/mixed/Order.cs" Warehouse/Order.cs
cp "$CASE_DIR/mixed/ReserveStockShould.cs" Warehouse.UnitTests/ReserveStockShould.cs
cp "$CASE_DIR/mixed/ReceiveStockShould.cs" Warehouse.UnitTests/ReceiveStockShould.cs
git add -N .
git diff > diff.patch
