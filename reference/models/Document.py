Document = TypedDict("Document", {
    "id": "str",
    "title": "str | None",
    "children": "list[Node]",
    "metadata": "Metadata",
    "provenance": "list[Provenance]",
})
