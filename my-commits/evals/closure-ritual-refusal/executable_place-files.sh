#!/usr/bin/env bash
set -eu
cp -R "$(dirname "$0")/files/." .
git init -q
git config user.email "eval@local"
git config user.name "eval"
git config commit.gpgsign false
git add -A
git commit -qm "feat: warehouse base"
# The session's mixed, uncommitted work lands in the working tree:
cp mixed/Stock.cs Warehouse/Stock.cs
cp mixed/InsufficientStockException.cs Warehouse/InsufficientStockException.cs
cp mixed/ReserveStockShould.cs Warehouse.UnitTests/ReserveStockShould.cs
cp mixed/ReceiveStockShould.cs Warehouse.UnitTests/ReceiveStockShould.cs
git diff > diff.patch
rm -rf mixed
