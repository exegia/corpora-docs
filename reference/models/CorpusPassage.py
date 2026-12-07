CorpusPassage = TypedDict("CorpusPassage", {
    "ref": "str",
    "text": "str",
    "node": "int | None",
    "tokens": "list[PassageToken] | None",
})
