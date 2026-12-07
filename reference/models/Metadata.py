Metadata = TypedDict("Metadata", {
    "title": "str | None",
    "creators": "list[str]",
    "language": "str | None",
    "publisher": "str | None",
    "date": "str | None",
    "description": "str | None",
    "identifier": "str | None",
    "rights": "str | None",
    "subjects": "list[str]",
    "properties": "list[Property]",
})
