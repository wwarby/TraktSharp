#!/usr/bin/env bash
# Regenerates the contract files the tests check TraktSharp against, from a clone of github.com/trakt/trakt-api.
#   tools/contracts/update.sh ../trakt-api
set -euo pipefail
api="${1:?usage: update.sh <path to trakt-api clone>}/projects/api/src/contracts"
here="$(cd "$(dirname "$0")" && pwd)"
out="$here/../../TraktSharp.Tests/Contracts"
tmp="$(mktemp -d)"

python3 "$here/extract_routes.py" "$api" "$tmp/routes.json" > /dev/null
{
	echo "# Routes extracted from Trakt's official API contracts (github.com/trakt/trakt-api, projects/api/src/contracts)."
	echo "# Method, path, auth. Regenerate when Trakt adds endpoints."
	python3 -c 'import json,sys; [print(r["method"], r["path"]) for r in json.load(open(sys.argv[1]))]' "$tmp/routes.json"
} > "$out/routes.txt"

python3 "$here/extract_fields.py" "$api" > "$out/fields.txt"
rm -rf "$tmp"
echo "Updated $out/routes.txt and $out/fields.txt"
