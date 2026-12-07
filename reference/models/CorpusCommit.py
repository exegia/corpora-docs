CorpusCommit = TypedDict("CorpusCommit", {
    "id": "str",
    "document_id": "str",
    "sha": "str",
    "message": "str",
    "author_name": "str | None",
    "author_email": "str | None",
    "branch": "str | None",
    "committed_at": "str | None",
})
