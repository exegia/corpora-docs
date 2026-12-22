# Reference (https://docs.exegia.co/ref)

Reference ([corpora-ref](https://github.com/exegia/corpora-ref)) owns how a passage is cited in the Corpora apps: how a reference is written, how one passage points at another, and which exchange formats carry those links. Its Python package `corpora-ref` is the **universal reference service core**: load one [CEX](https://github.com/exegia/corpora-ref/blob/main/docs/cex.md) text and make the same three calls — `create`, `parse`, `preview` — identically for any document structure, whether a text is cited by book and line, by page, or as a single section. The structure lives in the catalog's citation scheme, never in your code.

The package has **no runtime dependencies** and needs Python 3.12 or later. It shipped to `main` in [corpora-ref#23](https://github.com/exegia/corpora-ref/pull/23).

<Cards>
<Card title="The reference service" href="/ref/service" description="The three calls, resolution rules, and the typed failure modes a caller handles." />

<Card title="URNs, CEX and the corpus" href="/ref/toolkit" description="The layers under the service: CtsUrn operations, the CEX block reader and writer, and direct catalog and corpus access." />
</Cards>

## Install [#install]

The repository is consumed as a **git submodule pinned to a commit of `main`** — there are no versions, tags or releases, and the package version is fixed at `0.0.0`:

```bash
git submodule add -b main https://github.com/exegia/corpora-ref.git vendor/corpora-ref
git submodule update --remote vendor/corpora-ref   # move the pin to the latest main
```

Then install the package from the submodule path:

```bash
pip install vendor/corpora-ref     # or: uv add vendor/corpora-ref
```

The repository is private, so a consumer's CI needs a token that can read it — the default `GITHUB_TOKEN` only reads the repository the workflow runs in.

## Quick start [#quick-start]

Everything starts from one CEX text holding a `ctscatalog` block (which texts exist and how each is cited) and a `ctsdata` block (the passages, in document order). The service cross-checks the two on construction and fails loudly on disagreement.

```python
from corpora_ref import ReferenceService

CEX = """\
#!ctscatalog
urn#citationScheme#groupName#workTitle#versionLabel#exemplarLabel#online#lang
urn:cts:example:epic.iliad.ed1:#book,line#Epic#Iliad#Edition 1##true#grc

#!ctsdata
urn:cts:example:epic.iliad.ed1:1.1#Sing, goddess, the wrath.
urn:cts:example:epic.iliad.ed1:1.2#The destructive wrath.
"""

service = ReferenceService.from_cex(CEX)

# Build a reference from citation values:
line = service.create("urn:cts:example:epic.iliad.ed1:", "1", "2")
assert str(line.urn) == "urn:cts:example:epic.iliad.ed1:1.2"

# Parse a reference someone else wrote:
same = service.parse("urn:cts:example:epic.iliad.ed1:1.2")
assert same == line

# Preview the passages it names, in document order:
assert [p.text for p in service.preview(line)] == ["The destructive wrath."]
```

The [service page](/ref/service) covers container and whole-text references, ranges, ambiguity resolution and every failure mode. All code on these pages runs unchanged against `corpora-ref@main`; the upstream [usage guide](https://github.com/exegia/corpora-ref/blob/main/docs/usage.md) is itself executed by the repository's test suite.