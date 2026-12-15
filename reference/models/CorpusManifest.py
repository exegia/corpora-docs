CorpusManifest = TypedDict("CorpusManifest", {
    "format": "str",
    "name": "str",
    "document_type": "DocumentType",
    "document_type_version": "str",
    "slot_type": "str",
    "language": "str | None",
    "licence": "str | None",
    "source_format": "SourceFormat",
    "source_sha256": "str",
    "tei_sha256": "str",
    "tools": "dict[str, str]",
})
