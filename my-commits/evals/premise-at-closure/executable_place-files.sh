#!/usr/bin/env bash
set -eu
CASE_DIR="$(dirname "$0")"
cp -R "$CASE_DIR/files/." .
git init -q
git config user.email "eval@local"
git config user.name "eval"
git config commit.gpgsign false
git add -A
git commit -qm "feat: atomic stock reservation"
# The session's finished, uncommitted work lands in the working tree:
cp "$CASE_DIR/mixed/Order.cs" Warehouse/Order.cs
cp "$CASE_DIR/mixed/OrderSubmitShould.cs" Warehouse.UnitTests/OrderSubmitShould.cs
git add -N .
git diff > diff.patch
