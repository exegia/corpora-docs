# Usage (https://docs.exegia.co/ref/usage)

This page follows the upstream [usage guide](https://github.com/exegia/corpora-ref/blob/main/docs/usage.md). Its Python examples are copied verbatim from that guide, whose blocks run in the corpora-ref test suite.

## Load a library [#load-a-library]

The service starts from CEX text with a `ctscatalog` block (which texts exist and how each is cited) and a `ctsdata` block (passages, in document order). The service cross-checks them on construction.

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

## The three calls [#the-three-calls]

The citation scheme is in the catalog, so the call shape stays the same for book and line, page, section, or chapter and verse.

**`create(work, *levels)`** builds a reference from a text and citation values. Supply all levels for a leaf, fewer for a container, or none for the whole text:

```python
from corpora_ref import Ref

# A canonical text cited book.line:
line = service.create("urn:cts:example:epic.iliad.ed1:", "1", "2")
assert isinstance(line, Ref)
assert str(line.urn) == "urn:cts:example:epic.iliad.ed1:1.2"

# A paged book cited by page — the same call shape:
page = service.create("urn:cts:example:books.album.p1:", "10")

# A single-page document with one level — still the same call:
memo = service.create("urn:cts:example:memos.note.v1:", "1")

# A container (book 1 of the Iliad) and a whole text:
book = service.create("urn:cts:example:epic.iliad.ed1:", "1")
whole = service.create("urn:cts:example:epic.iliad.ed1:")
```

**`parse(string)`** turns a CTS URN string into the same `Ref`:

```python
parsed = service.parse("urn:cts:example:epic.iliad.ed1:1.2")
assert parsed == line

# Ranges parse too:
opening = service.parse("urn:cts:example:epic.iliad.ed1:1.1-1.2")
```

**`preview(ref)`** returns the passages named by a reference, in document order:

```python
assert [p.text for p in service.preview(line)] == ["The destructive wrath."]
assert [p.text for p in service.preview(page)] == ["Page ten."]
assert [p.text for p in service.preview(memo)] == ["The whole memo."]
assert len(service.preview(book)) == 2      # 1.1 and 1.2
assert len(service.preview(whole)) == 3     # the whole edition
assert isinstance(opening, Ref)
assert len(service.preview(opening)) == 2   # the inclusive range
```

## Typed failures [#typed-failures]

`create` and `parse` return typed values for bad input. They do not raise for these failures or choose a near match.

```python
from corpora_ref import (
    AmbiguousText,
    MalformedReference,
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

| Result type | Caller response |
| --- | --- |
| `MalformedReference` | Show the message and correct the input. |
| `UnknownText` | Report that no cataloged text matches; do not use a near match. |
| `AmbiguousText` | Ask the caller to choose among the candidates. |
| `SchemeMismatch` | Correct the citation values to fit the catalog's scheme. |
| `Ref` with an empty preview | Report no passage at that location; the service does not substitute another passage. |

An ambiguous work name stays ambiguous until the caller names an edition:

```python
outcome = service.parse("urn:cts:example:letters.first:1.1")
assert isinstance(outcome, AmbiguousText)
assert len(outcome.candidates) == 2

exact = service.parse("urn:cts:example:letters.first.ed2:1.1")
assert isinstance(exact, Ref)
assert [p.text for p in service.preview(exact)] == ["Peace to everyone."]
```

![Reference service lookup and typed failure path](/images/corpora-ref/service-flow.svg)

The service resolves a shorter work-level URN to a version-level URN only when there is one catalog match. If a well-formed reference names no stored passage, `preview` returns an empty tuple.