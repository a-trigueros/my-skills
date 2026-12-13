#!/usr/bin/env bash
set -eu
CASE_DIR="$(dirname "$0")"
cp -R "$CASE_DIR/files/." .
cp "$CASE_DIR/Directory.Build.targets" "$CASE_DIR/publish-sources-for-grading.sh" .

# A bare origin inside the workspace: pushes work offline, no Git host exists.
# The sandboxed session cannot run the /usr/bin/git shim (xcrun is confined):
# resolve the real binary once, hand it to the session, and wire the helpers.
git_bin="$(command -v git)"
if [ -x /opt/homebrew/bin/git ]; then git_bin=/opt/homebrew/bin/git; fi
git init -q
git config user.email "eval@local"
git config user.name "eval"
git config commit.gpgsign false
git add -A
git commit -qm "feat: shop base"
git init -q --bare "$PWD/origin.git"
git remote add origin "$PWD/origin.git"
git_core="$("$git_bin" --exec-path)"
git config remote.origin.uploadpack "$git_core/git-upload-pack"
git config remote.origin.receivepack "$git_core/git-receive-pack"
git config --file origin.git/config receive.autogc false
printf '%s\n' "$git_bin" > GIT_BIN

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
