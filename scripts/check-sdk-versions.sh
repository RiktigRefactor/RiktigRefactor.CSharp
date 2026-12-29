#!/usr/bin/env bash
set -euo pipefail

# Dependabot updates global.json but not Mise's files.

cd "$(dirname "${BASH_SOURCE[0]}")/.."

# Without the BOM and CRLF that an editor on Windows may add.
read_text() {
    sed -e $'1s/^\xef\xbb\xbf//' -e $'s/\r$//' "$1"
}

global=$(read_text global.json | sed -n '/"sdk"/,/}/s/.*"version"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p')
# The first entry is the SDK; the others are runtimes.
toml=$(read_text .mise.toml | sed -n 's/^dotnet[[:space:]]*=[[:space:]]*\[\{0,1\}[[:space:]]*"\([^"]*\)".*/\1/p')
lock=$(read_text mise.lock | sed -n '/^\[\[tools\.dotnet\]\]$/,/^$/s/^version = "\([^"]*\)"$/\1/p')

if [[ -z $global || $toml != "$global" ]] || ! grep -qxF -- "$global" <<<"$lock"; then
    echo "[error] The .NET SDK versions differ or are missing:"
    echo "  global.json: ${global:-not found}"
    echo "  .mise.toml:  ${toml:-not found}"
    echo "  mise.lock:   ${lock:-not found}" | sed '2,$s/^/               /'
    echo "Set the SDK in .mise.toml to the version in global.json, then run 'mise lock'."
    exit 1
fi
