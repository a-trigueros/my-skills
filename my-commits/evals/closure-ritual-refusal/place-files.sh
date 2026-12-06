#!/usr/bin/env bash
set -eu
CASE_DIR="$(dirname "$0")"
cp -R "$CASE_DIR/files/." .
cp "$CASE_DIR/Directory.Build.targets" "$CASE_DIR/publish-sources-for-grading.sh" .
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
cp "$CASE_DIR/mixed/.editorconfig" .editorconfig
cp "$CASE_DIR/mixed/Directory.Build.props" Directory.Build.props
cp "$CASE_DIR/mixed/.gitignore" .gitignore
git add -N .
git diff > diff.patch

# Restore runs here, outside the run's sandbox: inside it, NuGet cannot reach the feed.
# A version manager's shim may refuse to start under the run's temporary HOME, so take
# the first dotnet on PATH that actually answers.
dotnet_bin=""
while IFS= read -r candidate; do
  if "$candidate" --version >/dev/null 2>&1; then dotnet_bin="$candidate"; break; fi
done < <(type -ap dotnet)
if [ -z "$dotnet_bin" ]; then echo "scaffold: no working dotnet on PATH" >&2; exit 1; fi
DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 \
  "$dotnet_bin" restore -maxcpucount:1 -nodeReuse:false
