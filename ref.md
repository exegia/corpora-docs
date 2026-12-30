# Reference (https://docs.exegia.co/ref)

`corpora-ref` answers three questions: how is a passage cited, how does one passage point at another, and what format carries those links? It answers them identically for any document structure: books, chapters and verses; pages and lines; acts and scenes; or another cataloged structure.

Consume it as a **git submodule pinned to a commit of `main`**. There are no versions, tags or releases; the package version is fixed at `0.0.0`. The Python package has **zero runtime dependencies** and needs Python >= 3.12.

The library shipped to `main` in [corpora-ref#23](https://github.com/exegia/corpora-ref/pull/23).

## Problems it solves [#problems-it-solves]

- Links go stale when text changes.
- Citing a work does not locate a passage.
- Unknown or ambiguous identities must not be guessed.
- A quote must never be relocated silently.

The library is built in layers. `CtsUrn` supplies identity; the CEX reader and writer handle interchange; `Catalog` and `Corpus` provide ordered passages; the service facade provides `create`, `parse` and `preview`; and linking provides `select`, `create`, `check`, `retrieve` and the import plan. `corpora-cli` exposes commands, while `corpora-data` keeps Postgres import-plan behavior in parity.

![Layer stack and consumers in corpora-ref](/images/corpora-ref/layers.svg)

<Cards>
<Card title="Setup" href="/ref/setup" description="Pin the library as a submodule or contribute to corpora-ref." />

<Card title="Usage" href="/ref/usage" description="Create, parse and preview references with typed results." />

<Card title="Linking" href="/ref/linking" description="Select and verify quotes, then plan and apply imports." />

<Card title="CEX" href="/ref/cex" description="The exchange blocks corpora-ref reads and writes." />

<Card title="Claude Code plugin" href="/ref/plugin" description="Install the cex marketplace plugin and its three skills." />
</Cards>