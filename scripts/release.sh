#!/usr/bin/env bash
set -euo pipefail

usage() {
    cat >&2 <<'USAGE'
Usage: ./release X.Y.Z       Release version X.Y.Z from main on origin
       ./release prerelease  Publish a prerelease of main on origin
USAGE
    exit 2
}

[[ $# -eq 1 ]] || usage
if [[ "$1" != prerelease && ! "$1" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
    usage
fi

if [[ "$1" == prerelease ]]; then
    gh workflow run prerelease.yml --ref main
    gh workflow run npm-publish.yml --ref main
    exit
fi

# Pushing the tag is what starts the release workflows.
tag="v$1"
git fetch origin main
tags_on_origin="$(git ls-remote --tags origin "refs/tags/$tag")"
if [[ -n "$tags_on_origin" ]] || git rev-parse --quiet --verify "refs/tags/$tag" >/dev/null; then
    echo "[error] Tag $tag already exists" >&2
    exit 1
fi
git tag "$tag" origin/main
if ! git push origin "refs/tags/$tag"; then
    git tag --delete "$tag"
    exit 1
fi
