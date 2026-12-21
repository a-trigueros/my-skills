#!/usr/bin/env bash
set -eu
cp -R "$(dirname "$0")/files/." .
cp "$(dirname "$0")/Directory.Build.targets" "$(dirname "$0")/publish-sources-for-grading.sh" .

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
