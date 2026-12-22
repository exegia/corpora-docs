"""Verify the built sidebar, stable operation URLs and cross-guide links."""

import json
import sys
from pathlib import Path

site = Path(sys.argv[1])
spec = json.loads(Path("docs/openapi.json").read_text())
tree, = (site / "_fumapress/page-tree").glob("default.*.json")
tree_data = json.loads(tree.read_text())
if isinstance(tree_data.get("data"), str):
    tree_data["data"] = json.loads(tree_data["data"])
children = tree_data["data"]["children"]
libraries = next(node for node in children if node["name"] == "Libraries")
expected = ["API", "GraphQL", "CLI", "MCP", "Core", "Data", "Reference", "Auth"]
if [node["name"] for node in libraries["children"]] != expected:
    raise ValueError("Incomplete or reordered Libraries sidebar")

operations = [
    op["operationId"] for item in spec["paths"].values()
    for op in item.values() if isinstance(op, dict) and "operationId" in op
]
pages = ["api/" + op for op in operations]
pages += ["data", "cli", "api/endpoints", "core/models", "graphql/explorer",
          "cli/sidecar-protocol-v1", "cli/reference-linking", "ref/service", "ref/toolkit",
          "mcp-tools", "auth", "project/overview", "contributing/multi-repo-docs"]
for page in pages:
    if not (site / page / "index.html").is_file():
        raise FileNotFoundError(page)
for page, anchor in [("cli", "save-an-epub-job"), ("api/endpoints", "local-epub-jobs")]:
    if f'id="{anchor}"' not in (site / page / "index.html").read_text():
        raise ValueError(f"Missing /{page}#{anchor}")
for file in ["api/search.json", "llms.txt", "db/index.html", "fixtures/tiny.corpus", "reference/schema.graphql", "images/cli/corpora-tui.gif"]:
    if not (site / file).is_file():
        raise FileNotFoundError(file)
print(f"Verified eight library sections, {len(operations)} operations and EPUB handoff links")
