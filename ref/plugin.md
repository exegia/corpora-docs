# Claude Code plugin (https://docs.exegia.co/ref/plugin)

The corpora-ref repository root is a local Claude Code plugin marketplace, declared in `.claude-plugin/marketplace.json`. It ships one plugin, `cex`.

## Install [#install]

From a clone of corpora-ref, register the marketplace and install the plugin:

```bash
claude plugin marketplace add /path/to/corpora-ref
claude plugin install cex@corpora-ref
```

Or add it to `.claude/settings.local.json`, which is machine-specific and must not be committed:

```json
{
  "extraKnownMarketplaces": {
    "corpora-ref": {
      "source": { "source": "directory", "path": "/absolute/path/to/corpora-ref" }
    }
  },
  "enabledPlugins": { "cex@corpora-ref": true }
}
```

## Skills [#skills]

| Skill and invocation | Trigger and contents |
| --- | --- |
| `cex:format` (`/cex:format`) | Reading, writing or reviewing CEX. Auto-loads for `.cex` content or block labels. Carries the verbatim 3.0.1 specification. |
| `cex:canonical` (`/cex:canonical`) | Constructing, parsing or validating CTS URNs. Auto-loads on `urn:cts:` values. Carries the verbatim 2.0.rc.1 specification. |
| `cex:api-reference` (`/cex:api-reference`) | Python API reference for `urn-citation`, `cite-exchange` and `citable-corpus`, with one reference file per package. |

The Python CITE stack is a **development-only GPL test oracle**, not a runtime dependency. corpora-ref itself is MIT and has no runtime dependencies; do not install the GPL stack to use corpora-ref.

Inside the corpora-ref repository, [`docs/cex.md`](https://github.com/exegia/corpora-ref/blob/main/docs/cex.md) is the richer CEX reference. The `cex:format` skill explicitly defers to it there.