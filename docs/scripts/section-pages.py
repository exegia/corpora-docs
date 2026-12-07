"""Build Fumapress pages from the repository’s existing guide and mirror sources."""

import json
import re
import shutil
from html.parser import HTMLParser
from pathlib import Path

DOCS = Path(__file__).resolve().parents[1]
ROOT = DOCS.parent
PAGES = DOCS / "content"


class Attributes(HTMLParser):
    def handle_starttag(self, tag, attrs):
        self.values = dict(attrs)


def markdown(source, asset_prefix):
    """Keep fenced examples verbatim. Translate standalone Mintlify elements."""
    rendered = []
    fence = None
    for line in source.splitlines():
        marker = re.match(r"^\s*(`{3,}|~{3,})", line)
        if marker and (fence is None or marker[1].startswith(fence)):
            fence = marker[1] if fence is None else None
            if line.strip() == "```env":
                line = "```dotenv"
            rendered.append(line)
            continue
        tag = re.fullmatch(r"\s*<(/?)(AccordionGroup|Accordion|Card|Columns|CodeGroup|Steps?|Tabs?|ParamField|Note|Warning|Tip|Info)\b.*>\s*", line)
        if fence is not None or not tag:
            if not fence and asset_prefix:
                line = line.replace('src="/images/', f'src="/{asset_prefix}/images/')
            rendered.append(line)
            continue
        closing, name = tag.groups()
        label = ""
        if not closing:
            parser = Attributes()
            parser.feed(line.strip())
            attrs = parser.values
            title = attrs.get("title", "")
            if name == "ParamField":
                label = "`" + attrs["path"] + "` · `" + attrs["type"] + "`"
                if "required" in attrs:
                    label += " (required)"
                if attrs.get("default"):
                    label += " · default `" + attrs["default"] + "`"
            elif title:
                label = f"**[{title}]({attrs['href']})**" if attrs.get("href") else f"**{title}**"
            elif name in {"Note", "Warning", "Tip", "Info"}:
                label = f"**{name}**"
        rendered.extend(["", label, ""])
    return "\n".join(rendered) + "\n"


def write_page(file):
    rel = file.relative_to(ROOT)
    dest = (PAGES / rel).with_suffix(".mdx")
    text = file.read_text()
    if not text.startswith("---\n"):
        title = next(line[2:] for line in text.splitlines() if line.startswith("# "))
        text = f"---\ntitle: {json.dumps(title)}\n---\n" + text.replace("# " + title, "", 1)
    dest.parent.mkdir(parents=True, exist_ok=True)
    if rel.parts[0] in {"backend", "project"} or rel.name == "quickstart.mdx":
        end = text.index("\n---", 3) + 4
        text = text[:end] + "\n\nThis archived guide describes the original backend project. See the [current backend brief](/backend) and [deployed API](/api).\n" + text[end:]
    prefix = "/".join(rel.parts[:2]) if rel.parts[0] == "content" else ""
    dest.write_text(markdown(text, prefix))


def navigation_pages(node):
    if isinstance(node, str):
        yield node
    else:
        for item in node.get("pages", []):
            yield from navigation_pages(item)


def main():
    for generated in [PAGES / "content", DOCS / "public/content"]:
        if generated.exists():
            shutil.rmtree(generated)
    groups = json.loads((ROOT / "docs.json").read_text())["navigation"]["groups"]
    for group in groups:
        for page in navigation_pages(group):
            if page == "index":
                continue  # The public homepage comes from the live documentation.
            source = next((ROOT / (page + ext) for ext in (".mdx", ".md") if (ROOT / (page + ext)).is_file()), None)
            if source is None:
                raise FileNotFoundError(page)
            write_page(source)
    for file in sorted((ROOT / "content/context-fabric").glob("*.md")):
        write_page(file)
    for file in (ROOT / "content").rglob("*"):
        if file.is_file() and file.suffix.lower() in {".png", ".jpg", ".jpeg", ".svg", ".gif", ".webp"}:
            dest = DOCS / "public" / file.relative_to(ROOT)
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(file, dest)
    for folder, title in [("content", "More libraries"), ("content/corpora-auth", "Auth"), ("content/context-fabric", "Context-Fabric")]:
        (PAGES / folder / "meta.json").write_text(json.dumps({"title": title}) + "\n")


if __name__ == "__main__":
    main()
