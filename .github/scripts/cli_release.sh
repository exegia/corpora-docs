#!/usr/bin/env bash
# Gather what changed between two Corpora CLI releases into .cli-release/,
# for the "Update CLI guide" workflow.
#
#   VERSION   release tag to document (default: the latest stable release)
#   GH_TOKEN  token for `gh`
#
# Expects exegia/corpora-cli checked out with full history in .cli-src.
# Writes VERSION and PREVIOUS to $GITHUB_OUTPUT when it is set.
set -euo pipefail
repo=exegia/corpora-cli
out=.cli-release
mkdir -p "$out"

tags=$(gh api --paginate "repos/$repo/releases?per_page=100" \
    --jq '.[] | select(.draft or .prerelease | not) | .tag_name' \
    | grep -E '^v[0-9]+\.[0-9]+\.[0-9]+$' | sort -V)
version=${VERSION:-$(printf '%s\n' "$tags" | tail -1)}
if ! printf '%s\n' "$tags" | grep -qx -- "$version"; then
    echo "::error::$version is not a published stable release of $repo"
    exit 1
fi
previous=$(printf '%s\n' "$tags" | grep -B1 -x -- "$version" | head -1)
[ "$previous" != "$version" ] || previous=""
echo "Documenting $version (previous release: ${previous:-none})"
if [ -n "${GITHUB_OUTPUT:-}" ]; then
    { echo "version=$version"; echo "previous=$previous"; } >> "$GITHUB_OUTPUT"
fi

gh release view "$version" --repo "$repo" --json body,url \
    --jq '"Release: \(.url)\n\n\(.body)"' > "$out/release-notes.md"

# Help text of a release, or nothing when that release no longer installs.
help_of() {
    local ref=$1 name=$2
    git -C .cli-src worktree add --quiet --detach "../$out/src-$name" "$ref"
    python3 -m venv "$out/venv-$name"
    if "$out/venv-$name/bin/pip" install --quiet --disable-pip-version-check "$out/src-$name" \
        && "$out/venv-$name/bin/python" .github/scripts/cli_help.py > "$out/help-$name.txt"; then
        return 0
    fi
    echo "::warning::Could not collect the help text of $ref"
    : > "$out/help-$name.txt"
}

help_of "$version" new
if [ ! -s "$out/help-new.txt" ]; then
    echo "::error::No help text for $version; nothing to compare the guide against"
    exit 1
fi
if [ -n "$previous" ]; then
    help_of "$previous" previous
    diff -u "$out/help-previous.txt" "$out/help-new.txt" > "$out/help.diff" || true
    git -C .cli-src diff --stat "$previous" "$version" -- src README.md install.sh \
        > "$out/files-changed.txt"
    git -C .cli-src log --no-merges --pretty='- %s' "$previous..$version" > "$out/commits.md"
else
    cp "$out/help-new.txt" "$out/help.diff"
    : > "$out/files-changed.txt"
    : > "$out/commits.md"
fi
