# The reference service (https://docs.exegia.co/ref/service)

One service object answers every reference question. Load it once from a CEX text; the catalog's citation scheme drives everything, so the same calls work for a poem cited `book,line`, a book cited by page, and a one-page memo. This page's library catalogs five texts across those structures, including two editions of the same letter (used below to show ambiguity):

```python
from corpora_ref import ReferenceService

CEX = """\
#!ctscatalog
urn#citationScheme#groupName#workTitle#versionLabel#exemplarLabel#online#lang
urn:cts:example:epic.iliad.ed1:#book,line#Epic#Iliad#Edition 1##true#grc
urn:cts:example:books.album.p1:#page#Books#An album#Printing 1##true#eng
urn:cts:example:memos.note.v1:#section#Memos#A single page#Draft##true#eng
urn:cts:example:letters.first.ed1:#chapter,verse#Letters#First letter#Edition 1##true#eng
urn:cts:example:letters.first.ed2:#chapter,verse#Letters#First letter#Edition 2##true#eng

#!ctsdata
urn:cts:example:epic.iliad.ed1:1.1#Sing, goddess, the wrath.
urn:cts:example:epic.iliad.ed1:1.2#The destructive wrath.
urn:cts:example:epic.iliad.ed1:2.1#The second book opens.
urn:cts:example:books.album.p1:10#Page ten.
urn:cts:example:books.album.p1:11#Page eleven.
urn:cts:example:memos.note.v1:1#The whole memo.
urn:cts:example:letters.first.ed1:1.1#Peace to all.
urn:cts:example:letters.first.ed2:1.1#Peace to everyone.
"""

service = ReferenceService.from_cex(CEX)
```

## `create(work, *levels)` [#creatework-levels]

Builds a reference from a text and citation values — all levels for a leaf node, fewer for a container, none for the whole text:

```python
from corpora_ref import Ref

# A canonical text cited book.line:
line = service.create("urn:cts:example:epic.iliad.ed1:", "1", "2")
assert isinstance(line, Ref)
assert str(line.urn) == "urn:cts:example:epic.iliad.ed1:1.2"

# A paged book cited by page — the same call shape:
page = service.create("urn:cts:example:books.album.p1:", "10")

# A container (book 1 of the Iliad) and a whole text:
book = service.create("urn:cts:example:epic.iliad.ed1:", "1")
whole = service.create("urn:cts:example:epic.iliad.ed1:")
```

## `parse(string)` [#parsestring]

Turns a CTS URN string into the same `Ref`, ranges included:

```python
parsed = service.parse("urn:cts:example:epic.iliad.ed1:1.2")
assert parsed == line

opening = service.parse("urn:cts:example:epic.iliad.ed1:1.1-1.2")
```

## `preview(ref)` [#previewref]

Returns the passages a reference names, in document order:

```python
assert [p.text for p in service.preview(line)] == ["The destructive wrath."]
assert [p.text for p in service.preview(page)] == ["Page ten."]
assert len(service.preview(book)) == 2      # 1.1 and 1.2
assert len(service.preview(whole)) == 3     # the whole edition
assert len(service.preview(opening)) == 2   # the inclusive range
```

## The failure modes you must handle [#the-failure-modes-you-must-handle]

`create` and `parse` never raise on bad input and never guess: they return a typed result. Switch on the type — `match` works well:

```python
from corpora_ref import (
    AmbiguousText,
    MalformedReference,
    Ref,
    RefFailure,
    SchemeMismatch,
    UnknownText,
)

def describe(outcome: "Ref | RefFailure") -> str:
    match outcome:
        case Ref():
            return f"resolved to {outcome.urn}"
        case MalformedReference():
            # Not a CTS URN, or a bad citation value. Show the message.
            return f"malformed: {outcome.message}"
        case UnknownText():
            # No cataloged text matches. Do not fall back to a near match.
            return f"unknown text: {outcome.urn}"
        case AmbiguousText():
            # Several texts match: the caller chooses, the service never does.
            options = ", ".join(str(e.urn) for e in outcome.candidates)
            return f"ambiguous, choose one of: {options}"
        case SchemeMismatch():
            # The passage does not fit the text's citation scheme.
            return f"scheme mismatch: {outcome.message}"
    raise AssertionError("unreachable")

assert describe(service.parse("not a urn")).startswith("malformed")
assert describe(service.parse("urn:cts:example:epic.odyssey.ed1:1.1")).startswith("unknown")
assert describe(service.create("urn:cts:example:epic.iliad.ed1:", "1", "2", "9")).startswith("scheme")
```

### Ambiguity is yours to resolve [#ambiguity-is-yours-to-resolve]

"First letter" exists in two editions, so a reference that names only the work comes back `AmbiguousText` with the candidates; naming the edition resolves it:

```python
outcome = service.parse("urn:cts:example:letters.first:1.1")
assert isinstance(outcome, AmbiguousText)
assert len(outcome.candidates) == 2

exact = service.parse("urn:cts:example:letters.first.ed2:1.1")
assert isinstance(exact, Ref)
assert [p.text for p in service.preview(exact)] == ["Peace to everyone."]
```

When exactly one text matches, resolution is not a guess — and it is never silent: the returned `Ref` carries the resolved version-level URN, which is also the pin (see the upstream [revision-pinning ADR](https://github.com/exegia/corpora-ref/blob/main/docs/revision-pinning.md)):

```python
resolved = service.parse("urn:cts:example:epic.iliad:1.1")
assert isinstance(resolved, Ref)
assert str(resolved.urn) == "urn:cts:example:epic.iliad.ed1:1.1"
```

### Not found is an empty preview, not an error [#not-found-is-an-empty-preview-not-an-error]

A well-formed reference into a cataloged text that names no passage previews to nothing — the service never substitutes a near match:

```python
missing = service.parse("urn:cts:example:epic.iliad.ed1:9.9")
assert isinstance(missing, Ref)
assert service.preview(missing) == ()
```

## Writing back out [#writing-back-out]

`write_cex` exports a catalog and corpus losslessly, or fails loudly if a value cannot be carried (see the upstream [delimiter decision](https://github.com/exegia/corpora-ref/blob/main/docs/cex-delimiter.md)):

```python
from corpora_ref import Catalog, Corpus, write_cex

round_tripped = write_cex(service.catalog, service.corpus)
assert Catalog.from_cex(round_tripped) == service.catalog
assert Corpus.from_cex(round_tripped) == service.corpus
```