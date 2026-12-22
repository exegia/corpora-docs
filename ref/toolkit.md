# URNs, CEX and the corpus (https://docs.exegia.co/ref/toolkit)

The service is a facade over three layers you can use directly: an always-valid `CtsUrn` value type, a safe CEX block reader and writer, and the `Catalog` and `Corpus` models. Everything on this page is importable from `corpora_ref`.

## CtsUrn: an always-valid value type [#ctsurn-an-always-valid-value-type]

`CtsUrn` is an immutable dataclass. Every instance that exists has passed validation — parse a string with `from_string` (which raises a typed `CtsUrnError` on bad input) or construct one from fields; `str()` round-trips:

```python
from corpora_ref import CtsUrn, CtsUrnError

urn = CtsUrn.from_string("urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:1.1")
assert urn.namespace == "greekLit"
assert urn.text_group == "tlg0012"
assert urn.work == "tlg001"
assert urn.version == "perseus-grc2"
assert urn.passage == "1.1"
assert str(urn) == "urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:1.1"

# Exactly as strict as parsing, without the exception:
assert CtsUrn.is_valid("urn:cts:greekLit:tlg0012.tlg001:1.1")
assert not CtsUrn.is_valid("urn:cts:greekLit:tlg0012.tlg001")   # missing final colon
assert not CtsUrn.is_valid("not a urn")
```

### Comparison and containment [#comparison-and-containment]

Three questions, each its own method: same work? containing work? containing passage? A `None` work field matches anything below it, and passage `1` contains `1.11` but not `12`:

```python
line = CtsUrn.from_string("urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:1.11")
book = line.set_passage("1")
work = line.drop_version().drop_passage()

assert book.work_equals(line)          # same work hierarchy, passage aside
assert work.work_contains(line)        # no version set, so every edition matches
assert book.passage_contains(line)     # 1 contains 1.11 …
assert not book.passage_contains(book.set_passage("12"))   # … but not 12
assert book.contains(line)             # both at once
```

### Ranges and subreferences [#ranges-and-subreferences]

A passage can be an inclusive range, and either side can carry an indexed substring (`@wrath[2]` names the second occurrence of "wrath"):

```python
span = CtsUrn.from_string("urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:1.1-1.10")
assert span.is_range()
assert span.range_begin() == "1.1"
assert span.range_end() == "1.10"

quoted = CtsUrn.from_string("urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:1.1@wrath[2]")
assert quoted.has_subreference()
assert quoted.subreference() == "wrath[2]"
assert str(quoted.drop_subreference()) == "urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:1.1"
```

### Derived copies [#derived-copies]

The original never changes: each `set_*` / `drop_*` call returns a new, revalidated URN. This is how you move a reference between editions or up the hierarchy:

```python
english = urn.set_version("perseus-eng3")
assert str(english) == "urn:cts:greekLit:tlg0012.tlg001.perseus-eng3:1.1"

notional = urn.drop_version()           # also drops the exemplar
assert str(notional) == "urn:cts:greekLit:tlg0012.tlg001:1.1"

whole = urn.drop_passage()
assert str(whole) == "urn:cts:greekLit:tlg0012.tlg001.perseus-grc2:"
```

Bad values fail at construction, so an invalid URN never exists:

```python
try:
    urn.set_passage("1..2")
except CtsUrnError:
    pass
else:
    raise AssertionError("an empty citation level must be rejected")
```

## The safe CEX block reader and writer [#the-safe-cex-block-reader-and-writer]

`read_blocks` splits any CEX 3.0.x text into labelled blocks — the ten block labels are in `CEX_LABELS` — validating column counts per block type. Blank lines and `//` comments are dropped, and nothing is ever dropped without a message:

```python
from corpora_ref import CexBlock, CexValueError, read_blocks, write_blocks

blocks = read_blocks("""\
#!cexversion
3.0

// a comment, dropped on read
#!ctsdata
urn:cts:example:epic.iliad.ed1:1.1#Sing, goddess, the wrath.
""")

assert [b.label for b in blocks] == ["cexversion", "ctsdata"]
assert blocks[1].rows == (("urn:cts:example:epic.iliad.ed1:1.1", "Sing, goddess, the wrath."),)
```

Writing validates everything reading does, so the result always reads back to the same blocks. CEX has no escaping, so a value that cannot be carried faithfully — one containing the delimiter, a line break, or `#!` — raises instead of silently altering text:

```python
text = write_blocks(blocks)
assert read_blocks(text) == blocks

try:
    write_blocks((CexBlock("ctsdata", (("urn:x", "value with a # inside"),)),))
except CexValueError:
    pass
else:
    raise AssertionError("an uncarriable value must be rejected")
```

`read_blocks_file(path)` does the same straight from a file, and both reader and writer take a `delimiter` keyword for corpora that use a different column separator.

## Catalog and corpus, directly [#catalog-and-corpus-directly]

`ReferenceService` exposes its two halves as `service.catalog` and `service.corpus`, and each also loads on its own. The catalog knows every text's citation scheme; the corpus holds the passages in document order and retrieves by URN containment, ranges included:

```python
from corpora_ref import Catalog, Corpus, CtsUrn, cross_check

CEX = """\
#!ctscatalog
urn#citationScheme#groupName#workTitle#versionLabel#exemplarLabel#online#lang
urn:cts:example:epic.iliad.ed1:#book,line#Epic#Iliad#Edition 1##true#grc

#!ctsdata
urn:cts:example:epic.iliad.ed1:1.1#Sing, goddess, the wrath.
urn:cts:example:epic.iliad.ed1:1.2#The destructive wrath.
urn:cts:example:epic.iliad.ed1:2.1#The second book opens.
"""

catalog = Catalog.from_cex(CEX)
entry = catalog.entry_for(CtsUrn.from_string("urn:cts:example:epic.iliad.ed1:"))
assert entry is not None
assert entry.citation_levels == ("book", "line")
assert entry.depth == 2
assert entry.work_title == "Iliad"

corpus = Corpus.from_cex(CEX)
assert len(corpus) == 3

# Containment retrieval: book 1 yields its two lines, in document order.
book_one = corpus.retrieve(CtsUrn.from_string("urn:cts:example:epic.iliad.ed1:1"))
assert [p.text for p in book_one] == ["Sing, goddess, the wrath.", "The destructive wrath."]

# Inclusive range retrieval:
span = corpus.retrieve(CtsUrn.from_string("urn:cts:example:epic.iliad.ed1:1.2-2.1"))
assert [str(p.urn) for p in span] == [
    "urn:cts:example:epic.iliad.ed1:1.2",
    "urn:cts:example:epic.iliad.ed1:2.1",
]

# The service runs this check on construction; run it yourself when loading halves separately:
cross_check(catalog, corpus)
```

`cross_check` raises a `CatalogError` when the two halves disagree — an online cataloged text with no passages, or passages for a text the catalog does not list — which is exactly what `ReferenceService.from_cex` enforces on load.