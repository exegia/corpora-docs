LibraryCorpus = TypedDict("LibraryCorpus", {
    "uid": "str",
    "name": "str",
    "language": "str | None",
    "type": "str | None",
    "category": "str | None",
    "version": "str",
    "available": "bool",
})
