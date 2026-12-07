CorpusVersion = TypedDict("CorpusVersion", {
    "id": "str",
    "label": "str",
    "title": "str",
    "at": "str",
    "current": "bool",
    "snapshot_key": "str | None",
    "files": "list[CorpusVersionFile] | None",
    "notes": "list[str] | None",
})
