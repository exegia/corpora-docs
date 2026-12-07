Provenance = TypedDict("Provenance", {
    "method": "str",
    "agent": "str | None",
    "sources": "list[Source]",
    "derived_from": "list[Reference]",
})
