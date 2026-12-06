#!/usr/bin/env bash
# Evaluation harness. Writes the workspace sources next to the test results, so a grader
# can read what the session produced without knowing the file names it chose.
#   TestResults/production-sources.txt  everything but the test projects
#   TestResults/test-sources.txt        the test projects
# Each file starts with a "// FILE: <path>" line.
set -eu
out=TestResults
mkdir -p "$out"
: > "$out/production-sources.txt"
: > "$out/test-sources.txt"
find . -type f \( -name '*.cs' -o -name '*.sql' -o -name '*.csproj' -o -name '*.ts' -o -name '*.tsx' -o -name '*.json' \) \
  -not -path '*/bin/*' -not -path '*/obj/*' -not -path './TestResults/*' -not -path './.claude/*' -not -path '*/node_modules/*' \
  | LC_ALL=C sort | while IFS= read -r file; do
  case "$file" in
    *Tests/*) target="$out/test-sources.txt" ;;
    *) target="$out/production-sources.txt" ;;
  esac
  printf '// FILE: %s\n\n' "${file#./}" >> "$target"
  cat "$file" >> "$target"
  printf '\n\n' >> "$target"
done
