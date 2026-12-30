# CEX (https://docs.exegia.co/ref/cex)

CEX is a plain-text, line-oriented exchange format made of labeled blocks. The delimiter is chosen by the author and is not declared in the file; `#` is conventional. There is no escaping, so a value cannot contain the delimiter or a line break. Every block is optional, including in an empty file. A block starts at a line holding its label and ends at the next label or end of file. Empty lines are ignored, and lines starting with `//` are comments.

This is a working guide, not a claim that corpora-ref implements or conforms to every part of a CEX specification. See the upstream [`docs/cex.md`](https://github.com/exegia/corpora-ref/blob/main/docs/cex.md) for the fuller reference and its distinctions between specification, parser behavior and local analysis.

## Blocks corpora-ref uses [#blocks-corpora-ref-uses]

Today the library reads and writes `#!ctscatalog` (text identity and citation scheme) and `#!ctsdata` (passage URNs and text). Passage rows stay in document order. This small example is copied verbatim from the upstream usage guide's CEX string:

```text
#!ctscatalog
urn#citationScheme#groupName#workTitle#versionLabel#exemplarLabel#online#lang
urn:cts:example:epic.iliad.ed1:#book,line#Epic#Iliad#Edition 1##true#grc

#!ctsdata
urn:cts:example:epic.iliad.ed1:1.1#Sing, goddess, the wrath.
urn:cts:example:epic.iliad.ed1:1.2#The destructive wrath.
```

The writer preserves catalog and corpus values on a round trip. If a value cannot be represented by the chosen delimiter, writing fails loudly instead of silently changing that value.

How links travel in CEX is still an open question. It is tracked in [corpora-ref issue 30](https://github.com/exegia/corpora-ref/issues/30).