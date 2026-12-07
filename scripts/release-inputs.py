"""Collect stable releases and the deployed HTTP contract for a documentation review."""

import json
import subprocess
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REGISTRY = ROOT / "sections/releases.json"
SPEC = ROOT / "docs/openapi.json"


def update():
    releases = json.loads(REGISTRY.read_text())
    for repo in releases:
        # A missing or inaccessible repository must fail the run. An accessible
        # repository with no releases has an empty result.
        query = f"repos/exegia/{repo}/releases?per_page=100"
        raw = subprocess.check_output(["gh", "api", "--paginate", "--slurp", query])
        stable = [r for page in json.loads(raw) for r in page if not r["draft"] and not r["prerelease"]]
        latest = max(stable, key=lambda release: release["published_at"], default=None)
        releases[repo] = latest["tag_name"] if latest else None
        print(f"{repo}: {releases[repo] or 'no published stable release'}")

    with urllib.request.urlopen("https://api.exegia.co/v1/openapi.json", timeout=30) as response:
        contract = json.load(response)
    if not contract.get("openapi") or "/v1/health" not in contract.get("paths", {}):
        raise ValueError("The deployed response is missing the Corpora API contract")
    if contract != json.loads(SPEC.read_text()):
        SPEC.write_text(json.dumps(contract, indent=2, ensure_ascii=False) + "\n")
    REGISTRY.write_text(json.dumps(releases, indent=2) + "\n")


if __name__ == "__main__":
    update()
