SectionEntry = TypedDict("SectionEntry", {
    "title": "str",
    "ref": "str",
    "otype": "str | None",
    "child_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "truncated": "bool | None",
})
