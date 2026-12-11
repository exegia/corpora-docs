"""Verify the built sidebar, stable operation URLs and cross-guide links."""

import json
import sys
from pathlib import Path

site = Path(sys.argv[1])
spec = json.loads(Path("docs/openapi.json").read_text())
tree, = (site / "_fumapress/page-tree").glob("default.*.json")
children = json.loads(tree.read_text())["data"]["children"]
libraries = next(node for node in children if node["name"] == "Libraries")
expected = ["API", "GraphQL", "CLI", "MCP", "Core", "Data", "Auth"]
if [node["name"] for node in libraries["children"]] != expected:
    raise ValueError("Incomplete or reordered Libraries sidebar")

operations = [
    op["operationId"] for item in spec["paths"].values()
    for op in item.values() if isinstance(op, dict) and "operationId" in op
]
pages = ["api/" + op for op in operations]
pages += ["backend", "data", "cli", "api/endpoints", "core/models", "graphql/explorer",
          "cli/sidecar-protocol-v1", "cli/reference-linking",
          "mcp-tools", "auth", "archive/context-fabric/01-getting-started", "project/overview", "contributing/multi-repo-docs"]
for page in pages:
    if not (site / page / "index.html").is_file():
        raise FileNotFoundError(page)
for page, anchor in [("cli", "epub-handoff"), ("api/endpoints", "local-epub-jobs")]:
    if f'id="{anchor}"' not in (site / page / "index.html").read_text():
        raise ValueError(f"Missing /{page}#{anchor}")
for file in ["api/search.json", "llms.txt", "db/index.html", "fixtures/tiny.corpus", "reference/schema.graphql", "images/cli/corpora-epub-handoff-help.svg"]:
    if not (site / file).is_file():
        raise FileNotFoundError(file)
print(f"Verified seven library sections, {len(operations)} operations and EPUB handoff links")
